// 地面に出す目印（HDRP 用）。ふちに線を引き、_Progress まで内側から塗る。
// UV の x は内側（手前）から外側（奥）、y は横。_Size は、奥行きと、内側・外側の横の長さ（m）。
Shader "FrameBlast/GroundMarker"
{
    Properties
    {
        [HDR] _Color("色", Color) = (1, 0.35, 0.15, 1)
        _Progress("塗った割合", Range(0, 1)) = 0
        _Alpha("濃さ", Range(0, 1)) = 1
        _Size("大きさ（奥行き・内側の横・外側の横）", Vector) = (1, 1, 1, 0)
        _Edge("ふちの線の太さ（m）", Float) = 0.09
        _BaseAlpha("塗っていないところの濃さ", Range(0, 1)) = 0.12
        _FillAlpha("塗ったところの濃さ", Range(0, 1)) = 0.34
    }

    HLSLINCLUDE
    #pragma target 4.5
    #pragma only_renderers d3d11 playstation xboxone xboxseries vulkan metal switch
    #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
    #include "Packages/com.unity.render-pipelines.high-definition/Runtime/ShaderLibrary/ShaderVariables.hlsl"
    ENDHLSL

    SubShader
    {
        Tags { "RenderPipeline" = "HDRenderPipeline" "RenderType" = "Transparent" "Queue" = "Transparent" }

        Pass
        {
            Name "ForwardOnly"
            Tags { "LightMode" = "ForwardOnly" }
            Blend One OneMinusSrcAlpha, Zero One
            ZWrite Off
            ZTest LEqual
            Cull Off
            Offset -1, -1

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            CBUFFER_START(UnityPerMaterial)
            float4 _Color;
            float4 _Size;
            float _Progress;
            float _Alpha;
            float _Edge;
            float _BaseAlpha;
            float _FillAlpha;
            CBUFFER_END

            struct Attributes
            {
                float3 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformWorldToHClip(TransformObjectToWorld(input.positionOS));
                output.uv = input.uv;
                return output;
            }

            float4 Frag(Varyings input) : SV_Target
            {
                float across = lerp(_Size.y, _Size.z, input.uv.x);
                // ふちまでの距離（m）
                float edge = min(min(input.uv.x, 1.0 - input.uv.x) * _Size.x, min(input.uv.y, 1.0 - input.uv.y) * across);
                float rim = 1.0 - smoothstep(_Edge * 0.6, _Edge, edge);
                float glow = exp(-edge * 3.0) * 0.18;

                float filled = step(input.uv.x, _Progress);
                // 塗り進んでいる先を、線で目立たせる
                float front = (1.0 - smoothstep(0.0, _Edge * 1.4, abs(input.uv.x - _Progress) * _Size.x)) * step(0.001, _Progress) * step(_Progress, 0.999);

                float alpha = saturate(lerp(_BaseAlpha, _FillAlpha, filled) + glow + rim * 0.75 + front * 0.5) * _Alpha;
                return float4(_Color.rgb * alpha, alpha);
            }
            ENDHLSL
        }
    }
}
