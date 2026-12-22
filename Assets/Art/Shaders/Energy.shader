// 光る技の見た目（HDRP 用）。後ろの色に足し合わせる。
// 頂点の色・テクスチャ・ふちの光・流れる模様を使える。
Shader "FrameBlast/Energy"
{
    Properties
    {
        [HDR] _Color("色", Color) = (1, 1, 1, 1)
        _MainTex("形（明るいところが光る）", 2D) = "white" {}
        _RimPower("ふちの光の細さ（0 で全体が光る）", Range(0, 6)) = 0
        _NoiseTex("模様", 2D) = "white" {}
        _NoiseStrength("模様の強さ", Range(0, 1)) = 0
        _NoiseSpeed("模様が流れる速さ（XY）", Vector) = (0, 0, 0, 0)
        _WhiteCore("明るいところを白くする強さ", Range(0, 1)) = 0.3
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
            Blend One One, Zero One
            ZWrite Off
            ZTest LEqual
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            TEXTURE2D(_NoiseTex);
            SAMPLER(sampler_NoiseTex);

            CBUFFER_START(UnityPerMaterial)
            float4 _Color;
            float4 _MainTex_ST;
            float4 _NoiseTex_ST;
            float4 _NoiseSpeed;
            float _RimPower;
            float _NoiseStrength;
            float _WhiteCore;
            CBUFFER_END

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionRWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
                float4 color : COLOR;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionRWS = TransformObjectToWorld(input.positionOS);
                output.positionCS = TransformWorldToHClip(output.positionRWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.uv = input.uv;
                output.color = input.color;
                return output;
            }

            float4 Frag(Varyings input) : SV_Target
            {
                float mask = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, TRANSFORM_TEX(input.uv, _MainTex)).r;
                if (_RimPower > 0.0)
                {
                    float3 view = GetWorldSpaceNormalizeViewDir(input.positionRWS);
                    mask *= pow(1.0 - abs(dot(normalize(input.normalWS), view)), _RimPower) + 0.06;
                }
                float noise = SAMPLE_TEXTURE2D(_NoiseTex, sampler_NoiseTex, TRANSFORM_TEX(input.uv, _NoiseTex) + _NoiseSpeed.xy * _Time.y).r;
                mask *= lerp(1.0, saturate(noise * 1.8 - 0.2), _NoiseStrength);

                float strength = mask * input.color.a;
                float3 color = _Color.rgb * input.color.rgb * strength;
                // いちばん明るいところを白に近づけて、光っているように見せる
                color += Luminance(color) * _WhiteCore * strength;
                return float4(color, 0.0);
            }
            ENDHLSL
        }
    }
}
