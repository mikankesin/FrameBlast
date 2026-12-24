// 水の玉の見た目（HDRP 用）。球のメッシュをゆらゆら波打たせ、後ろ（-Z）を少ししずくの形にする。
// 中は透けて、ふちほど濃く明るい。上からの光のてかりと、ゆれる水面の筋を足す。
Shader "FrameBlast/WaterOrb"
{
    Properties
    {
        [HDR] _DeepColor("中の色", Color) = (0.03, 0.2, 0.62, 1)
        [HDR] _EdgeColor("ふちの色", Color) = (0.35, 0.8, 1, 1)
        [HDR] _ShineColor("てかりの色", Color) = (1, 1, 1, 1)
        _Brightness("明るさ", Range(0, 10)) = 1.2
        _Opacity("中の濃さ（ふちは、いつも濃い）", Range(0, 1)) = 0.6
        _Tail("後ろへ伸びる長さ（球の直径を 1 とする）", Range(0, 3)) = 0.5
        _Wobble("波打つ大きさ", Range(0, 0.5)) = 0.16
        _NoiseScale("模様の細かさ", Range(0.5, 10)) = 2.4
        _FlowSpeed("模様が流れる速さ", Range(0, 10)) = 2.5
    }

    HLSLINCLUDE
    #pragma target 4.5
    #pragma only_renderers d3d11 playstation xboxone xboxseries vulkan metal switch
    #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
    #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
    #include "Packages/com.unity.render-pipelines.high-definition/Runtime/ShaderLibrary/ShaderVariables.hlsl"
    #include "ShotNoise.hlsl"
    ENDHLSL

    SubShader
    {
        Tags { "RenderPipeline" = "HDRenderPipeline" "RenderType" = "Transparent" "Queue" = "Transparent" }

        Pass
        {
            Name "ForwardOnly"
            Tags { "LightMode" = "ForwardOnly" }
            Blend One OneMinusSrcAlpha, Zero OneMinusSrcAlpha
            ZWrite On
            ZTest LEqual
            Cull Back

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            CBUFFER_START(UnityPerMaterial)
            float4 _DeepColor;
            float4 _EdgeColor;
            float4 _ShineColor;
            float _Brightness;
            float _Opacity;
            float _Tail;
            float _Wobble;
            float _NoiseScale;
            float _FlowSpeed;
            CBUFFER_END

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionRWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float3 flow : TEXCOORD2;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                float3 position = input.positionOS;
                // 前は 0、いちばん後ろで 1
                float tail = saturate(0.5 - position.z);
                float3 flow = input.normalOS * 0.5 * _NoiseScale + float3(0, 0, _Time.y * _FlowSpeed + ShotSeed());
                position += input.normalOS * (Noise(flow) - 0.5) * _Wobble;
                position.xy *= 1.0 - 0.5 * tail * tail;
                position.z -= tail * tail * tail * _Tail;
                output.flow = flow;
                output.positionRWS = TransformObjectToWorld(position);
                output.positionCS = TransformWorldToHClip(output.positionRWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }

            float4 Frag(Varyings input) : SV_Target
            {
                float3 view = GetWorldSpaceNormalizeViewDir(input.positionRWS);
                float3 normal = normalize(input.normalWS);
                // 水面のゆれの分だけ、面の向きをずらす
                float3 ripple = float3(Noise(input.flow * 1.7), Noise(input.flow * 1.7 + 13.0), Noise(input.flow * 1.7 + 29.0)) - 0.5;
                normal = normalize(normal + ripple * 0.7);
                float rim = pow(1.0 - saturate(dot(normal, view)), 2.2);

                // 水面の筋（むらの、ちょうど中間の高さのところ）
                float vein = 1.0 - smoothstep(0.0, 0.07, abs(Noise(input.flow * 2.3 + 5.0) - 0.5));
                float shine = pow(saturate(dot(normal, normalize(view + float3(0.25, 1.1, 0.0)))), 48.0);

                float3 color = lerp(_DeepColor.rgb, _EdgeColor.rgb, saturate(rim * 1.3 + vein * 0.35));
                float alpha = saturate(lerp(_Opacity, 1.0, rim) + vein * 0.2 + shine);
                return float4(color * _Brightness * alpha + _ShineColor.rgb * shine * 2.0, alpha);
            }
            ENDHLSL
        }
    }
}
