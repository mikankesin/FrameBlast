// 氷のつぶての見た目（HDRP 用）。角ばったメッシュ（IceShard）の面ごとに明るさを変え、
// ふちを白く光らせて、中に入ったひびと、ときどききらめく面を足す。
Shader "FrameBlast/IceCrystal"
{
    Properties
    {
        [HDR] _DeepColor("暗い面の色", Color) = (0.1, 0.38, 0.72, 1)
        [HDR] _LightColor("明るい面の色", Color) = (0.62, 0.92, 1, 1)
        [HDR] _RimColor("ふちの色", Color) = (1, 1, 1, 1)
        _Brightness("明るさ", Range(0, 10)) = 1.2
        _Opacity("濃さ（ふちは、いつも濃い）", Range(0, 1)) = 0.82
        _CrackScale("ひびの細かさ", Range(0.5, 20)) = 5
        _CrackStrength("ひびの強さ", Range(0, 1)) = 0.5
        _Glint("きらめきの強さ", Range(0, 10)) = 2.5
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
            float4 _LightColor;
            float4 _RimColor;
            float _Brightness;
            float _Opacity;
            float _CrackScale;
            float _CrackStrength;
            float _Glint;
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
                float3 positionOS : TEXCOORD2;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                float3 position = input.positionOS;
                output.positionOS = position;
                output.positionRWS = TransformObjectToWorld(position);
                output.positionCS = TransformWorldToHClip(output.positionRWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }

            float4 Frag(Varyings input) : SV_Target
            {
                float3 view = GetWorldSpaceNormalizeViewDir(input.positionRWS);
                float3 normal = normalize(input.normalWS);
                float facing = saturate(dot(normal, view));
                float rim = pow(1.0 - facing, 2.5);
                // 上からの光で、面ごとに明るさを分ける
                float light = saturate(normal.y * 0.45 + 0.5);

                float3 cell = input.positionOS * _CrackScale + ShotSeed();
                float crack = (1.0 - smoothstep(0.0, 0.05, abs(Noise(cell) - 0.5))) * _CrackStrength;
                // 光の方へ向いた面だけが、一瞬強く光る
                float glint = pow(saturate(dot(normal, normalize(view + float3(0.3, 0.9, 0.2)))), 24.0) * _Glint;

                float3 color = lerp(_DeepColor.rgb, _LightColor.rgb, saturate(light + crack * 0.6));
                color = lerp(color, _RimColor.rgb, saturate(rim + crack * 0.3));
                float alpha = saturate(lerp(_Opacity, 1.0, rim) + crack * 0.2);
                return float4(color * _Brightness * alpha + _RimColor.rgb * glint, alpha);
            }
            ENDHLSL
        }
    }
}
