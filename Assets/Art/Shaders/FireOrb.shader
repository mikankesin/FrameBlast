// 火の玉の見た目（HDRP 用）。球のメッシュを、模様に合わせて波打たせながら、後ろ（-Z）へ炎の形に伸ばす。
// 中心・中間・ふちの 3 色で塗り、後ろの方は模様に沿って切り抜く。
Shader "FrameBlast/FireOrb"
{
    Properties
    {
        [HDR] _CoreColor("中心の色", Color) = (1, 0.85, 0.4, 1)
        [HDR] _MidColor("中間の色", Color) = (1, 0.4, 0.06, 1)
        [HDR] _EdgeColor("ふちの色", Color) = (0.7, 0.08, 0.02, 1)
        _Brightness("明るさ", Range(0, 10)) = 2
        _Tail("後ろへ伸びる長さ（球の直径を 1 とする）", Range(0, 3)) = 1
        _Wobble("波打つ大きさ", Range(0, 0.5)) = 0.14
        _NoiseScale("模様の細かさ", Range(0.5, 10)) = 3
        _FlowSpeed("模様が後ろへ流れる速さ", Range(0, 10)) = 3
        _Cutoff("切り抜く強さ（大きいほど、尾がちぎれる）", Range(0, 1)) = 0.3
    }

    HLSLINCLUDE
    #pragma target 4.5
    #pragma only_renderers d3d11 playstation xboxone xboxseries vulkan metal switch
    #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
    #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
    #include "Packages/com.unity.render-pipelines.high-definition/Runtime/ShaderLibrary/ShaderVariables.hlsl"
    ENDHLSL

    SubShader
    {
        Tags { "RenderPipeline" = "HDRenderPipeline" "RenderType" = "Transparent" "Queue" = "Transparent" }

        Pass
        {
            Name "ForwardOnly"
            Tags { "LightMode" = "ForwardOnly" }
            Blend One Zero, Zero One
            ZWrite On
            ZTest LEqual
            Cull Back

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            CBUFFER_START(UnityPerMaterial)
            float4 _CoreColor;
            float4 _MidColor;
            float4 _EdgeColor;
            float _Brightness;
            float _Tail;
            float _Wobble;
            float _NoiseScale;
            float _FlowSpeed;
            float _Cutoff;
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
                float tail : TEXCOORD3;
            };

            float Hash(float3 p)
            {
                p = frac(p * 0.3183099 + 0.1);
                p *= 17.0;
                return frac(p.x * p.y * p.z * (p.x + p.y + p.z));
            }

            // 0〜1 の、なめらかなむら
            float Noise(float3 p)
            {
                float3 cell = floor(p);
                float3 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(
                    lerp(lerp(Hash(cell), Hash(cell + float3(1, 0, 0)), f.x),
                         lerp(Hash(cell + float3(0, 1, 0)), Hash(cell + float3(1, 1, 0)), f.x), f.y),
                    lerp(lerp(Hash(cell + float3(0, 0, 1)), Hash(cell + float3(1, 0, 1)), f.x),
                         lerp(Hash(cell + float3(0, 1, 1)), Hash(cell + float3(1, 1, 1)), f.x), f.y), f.z);
            }

            Varyings Vert(Attributes input)
            {
                Varyings output;
                float3 position = input.positionOS;
                // 前は 0、いちばん後ろで 1
                float tail = saturate(0.5 - position.z);
                // 弾ごとに模様をずらして、並んで飛んでも同じ形にならないようにする
                float seed = frac(dot(GetObjectToWorldMatrix()._m00_m10_m20, float3(3.1, 5.7, 2.3))) * 20.0;
                float3 flow = input.normalOS * 0.5 * _NoiseScale + float3(0, 0, _Time.y * _FlowSpeed + seed + tail * _Tail * _NoiseScale);

                float wave = Noise(flow) - 0.45;
                position += input.normalOS * wave * _Wobble * (0.5 + 1.5 * tail);
                position.xy *= 1.0 - 0.55 * tail * tail;
                position.z -= tail * tail * tail * _Tail * (0.7 + 0.6 * Noise(flow * 0.5 + 7.0));

                output.positionRWS = TransformObjectToWorld(position);
                output.positionCS = TransformWorldToHClip(output.positionRWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.flow = flow;
                output.tail = tail;
                return output;
            }

            float4 Frag(Varyings input) : SV_Target
            {
                float3 view = GetWorldSpaceNormalizeViewDir(input.positionRWS);
                float facing = saturate(dot(normalize(input.normalWS), view));
                float noise = Noise(input.flow * 1.3) * 0.6 + Noise(input.flow * 2.9 + 11.0) * 0.4;

                clip(noise + (1.0 - input.tail) * 1.2 - _Cutoff - 0.25 * input.tail);

                float heat = facing * 0.55 + noise * 0.95 - input.tail * 0.6;
                float3 color = lerp(_EdgeColor.rgb, _MidColor.rgb, smoothstep(0.22, 0.4, heat));
                color = lerp(color, _CoreColor.rgb, smoothstep(0.82, 1.15, heat));
                return float4(color * _Brightness, 1.0);
            }
            ENDHLSL
        }
    }
}
