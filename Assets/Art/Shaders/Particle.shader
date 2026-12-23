// 粒子のエフェクトの見た目（HDRP 用）。画像 × 色を、半透明か足し合わせで重ねる。
// 外部のエフェクト素材は HDRP に対応していないことが多いので、画像と粒子の動きだけを借りて、この材質に付け替える。
Shader "FrameBlast/Particle"
{
    Properties
    {
        [HDR] _Color("色", Color) = (1, 1, 1, 1)
        _MainTex("画像", 2D) = "white" {}
        _Brightness("明るさ（光るものは 1 より大きく）", Range(0, 20)) = 1
        _Additive("足し合わせの強さ（0 で半透明、1 で光）", Range(0, 1)) = 0
        _Desaturate("画像の色を抜く強さ（1 で、_Color の色だけになる）", Range(0, 1)) = 0
        _SoftDistance("地面や壁との境目をぼかす距離（m。0 でぼかさない）", Range(0, 3)) = 0.3
        [Enum(UnityEngine.Rendering.CompareFunction)] _ZTest("奥行きの比べ方（Always で、いつも手前に見える）", Float) = 4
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
            Blend One OneMinusSrcAlpha, Zero OneMinusSrcAlpha
            ZWrite Off
            ZTest [_ZTest]
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
            float4 _Color;
            float4 _MainTex_ST;
            float _Brightness;
            float _Additive;
            float _Desaturate;
            float _SoftDistance;
            CBUFFER_END

            struct Attributes
            {
                float3 positionOS : POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float eyeDepth : TEXCOORD1;
                float4 color : COLOR;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                float3 positionRWS = TransformObjectToWorld(input.positionOS);
                output.positionCS = TransformWorldToHClip(positionRWS);
                output.eyeDepth = -TransformWorldToView(positionRWS).z;
                output.uv = TRANSFORM_TEX(input.uv, _MainTex);
                output.color = input.color * _Color;
                return output;
            }

            float4 Frag(Varyings input) : SV_Target
            {
                float4 color = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
                color.rgb = lerp(color.rgb, max(color.r, max(color.g, color.b)), _Desaturate);
                color *= input.color;
                if (_SoftDistance > 0.0)
                {
                    float scene = LinearEyeDepth(LoadCameraDepth(input.positionCS.xy), _ZBufferParams);
                    color.a *= saturate((scene - input.eyeDepth) / _SoftDistance);
                }
                color.a = saturate(color.a);
                // 色に濃さをかけてから重ねる。後ろを隠す量を減らすほど、光の足し合わせに近づく
                return float4(color.rgb * color.a * _Brightness, color.a * (1.0 - _Additive));
            }
            ENDHLSL
        }
    }
}
