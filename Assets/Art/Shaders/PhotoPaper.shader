// 飛んでいる写真の紙（HDRP 用）。表は、白いふちと撮った絵。裏は、属性の色の帯が入った台紙。
// 頂点を動かして、風でしならせる。ふちは属性の色に光る。
Shader "FrameBlast/PhotoPaper"
{
    Properties
    {
        _Picture("撮った絵", 2D) = "gray" {}
        _PictureArea("絵の使う範囲（幅・高さ・左・下）", Vector) = (1, 1, 0, 0)
        _PaperColor("紙の色", Color) = (0.97, 0.965, 0.95, 1)
        _BackColor("裏の色", Color) = (0.86, 0.84, 0.79, 1)
        [HDR] _ElementColor("属性の色", Color) = (1, 1, 1, 1)
        _Border("ふちの太さ（紙の縦を 1 として）", Range(0, 0.3)) = 0.055
        _BottomBorder("下のふちの太さ", Range(0, 0.4)) = 0.055
        _Corner("角の丸み", Range(0, 0.2)) = 0.035
        _EdgeWidth("光るふちの太さ", Range(0, 0.1)) = 0.03
        _EdgeGlow("ふちの光の強さ", Range(0, 10)) = 1.5
        _Brightness("明るさ", Range(0, 5)) = 1.35
        _Shade("しなりの陰の強さ", Range(0, 1)) = 0.45
        _Bend("しなり", Range(0, 0.5)) = 0.12
        _Phase("揺れの進み", Float) = 0
        _Aspect("紙の横 ÷ 縦", Float) = 1.458
    }

    // 尾の光より後に描いて、絵に光が重ならないようにする（Queue は Transparent+10）
    HLSLINCLUDE
    #pragma target 4.5
    #pragma only_renderers d3d11 playstation xboxone xboxseries vulkan metal switch
    #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
    #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
    #include "Packages/com.unity.render-pipelines.high-definition/Runtime/ShaderLibrary/ShaderVariables.hlsl"
    ENDHLSL

    SubShader
    {
        Tags { "RenderPipeline" = "HDRenderPipeline" "RenderType" = "Transparent" "Queue" = "Transparent+10" }

        Pass
        {
            Name "ForwardOnly"
            Tags { "LightMode" = "ForwardOnly" }
            Blend One OneMinusSrcAlpha, Zero OneMinusSrcAlpha
            ZWrite On
            ZTest LEqual
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            TEXTURE2D(_Picture);
            SAMPLER(sampler_Picture);

            CBUFFER_START(UnityPerMaterial)
            float4 _PictureArea;
            float4 _PaperColor;
            float4 _BackColor;
            float4 _ElementColor;
            float _Border;
            float _BottomBorder;
            float _Corner;
            float _EdgeWidth;
            float _EdgeGlow;
            float _Brightness;
            float _Shade;
            float _Bend;
            float _Phase;
            float _Aspect;
            CBUFFER_END

            struct Attributes
            {
                float3 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionRWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
            };

            // 斜めの軸に沿って丸まり、端ほど大きくはためく
            float Curl(float2 p)
            {
                float along = dot(p, normalize(float2(0.85, 0.5)));
                float across = dot(p, normalize(float2(-0.5, 0.85)));
                return _Bend * (along * along * 1.8 + sin(along * 5.0 - _Phase) * 0.22 * abs(along) + across * across * 0.5);
            }

            Varyings Vert(Attributes input)
            {
                Varyings output;
                float2 p = input.positionOS.xy;
                const float e = 0.01;
                float height = Curl(p);
                float dx = (Curl(p + float2(e, 0)) - height) / e;
                float dy = (Curl(p + float2(0, e)) - height) / e;
                output.positionRWS = TransformObjectToWorld(float3(p, input.positionOS.z + height));
                output.positionCS = TransformWorldToHClip(output.positionRWS);
                // 表は -Z を向く
                output.normalWS = TransformObjectToWorldNormal(normalize(float3(dx, dy, -1.0)));
                output.uv = input.uv;
                return output;
            }

            float4 Frag(Varyings input, bool isFront : SV_IsFrontFace) : SV_Target
            {
                float3 view = GetWorldSpaceNormalizeViewDir(input.positionRWS);
                float3 normal = normalize(input.normalWS);
                bool front = dot(normal, view) > 0.0;
                normal = front ? normal : -normal;

                // 紙の縦を 1 とした、中心からの位置
                float2 size = float2(_Aspect, 1.0);
                float2 p = (input.uv - 0.5) * size;
                float2 q = abs(p) - (size * 0.5 - _Corner);
                float inside = -(length(max(q, 0.0)) + min(max(q.x, q.y), 0.0) - _Corner);
                float coverage = saturate(inside / max(fwidth(inside), 1e-5));
                clip(coverage - 0.01);

                float2 low = float2(_Border, _BottomBorder);
                float2 area = size - float2(_Border * 2.0, _Border + _BottomBorder);
                float2 pictureUV = (input.uv * size - low) / area;
                float2 margin = min(pictureUV, 1.0 - pictureUV);
                float onPicture = step(0.0, min(margin.x, margin.y));

                float3 picture = SAMPLE_TEXTURE2D(_Picture, sampler_Picture, saturate(pictureUV) * _PictureArea.xy + _PictureArea.zw).rgb;
                float stripe = step(abs(p.y), 0.13);
                float3 back = lerp(_BackColor.rgb, saturate(_ElementColor.rgb), stripe * 0.75);
                float3 color = front ? lerp(_PaperColor.rgb, picture, onPicture) : back;

                // 上からの光と、つやの帯
                float light = lerp(1.0 - _Shade, 1.0, saturate(normal.y * 0.6 + 0.55));
                float gloss = pow(saturate(dot(normal, normalize(view + float3(0.2, 0.9, 0.1)))), 40.0) * 0.35;
                float edge = 1.0 - smoothstep(_EdgeWidth * 0.6, _EdgeWidth, inside);
                color = color * light * _Brightness + gloss;
                color = lerp(color, _ElementColor.rgb * _EdgeGlow, edge);
                return float4(color * coverage, coverage);
            }
            ENDHLSL
        }
    }
}
