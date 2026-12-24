// 雷の矢の見た目（HDRP 用）。細長くした球のメッシュを、節ごとにずらしてギザギザの稲妻の形にする。
// 形は 1 秒に何度も切り替わる。前（+Z）の先はずらさないので、当たる場所は見た目と合う。
Shader "FrameBlast/ThunderBolt"
{
    Properties
    {
        [HDR] _CoreColor("中心の色", Color) = (1, 1, 0.85, 1)
        [HDR] _EdgeColor("ふちの色", Color) = (1, 0.72, 0.08, 1)
        _Brightness("明るさ", Range(0, 20)) = 3
        _Segments("ギザギザの節の数", Range(1, 16)) = 6
        _Jag("ギザギザの大きさ（太さを 1 とする）", Range(0, 4)) = 1.4
        _FlickerSpeed("形が切り替わる回数（1 秒あたり）", Range(0, 60)) = 22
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
            float4 _CoreColor;
            float4 _EdgeColor;
            float _Brightness;
            float _Segments;
            float _Jag;
            float _FlickerSpeed;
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
                float flicker : TEXCOORD2;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                float3 position = input.positionOS;
                float frame = floor(_Time.y * _FlickerSpeed) + floor(ShotSeed() * 5.0);
                float along = (position.z + 0.5) * _Segments;
                float node = floor(along);
                float2 from = float2(Hash(float3(node, frame, 1.7)), Hash(float3(node, frame, 8.3))) - 0.5;
                float2 to = float2(Hash(float3(node + 1.0, frame, 1.7)), Hash(float3(node + 1.0, frame, 8.3))) - 0.5;
                // 前の先は 0、後ろへいくほど大きくずれる
                float spread = saturate((0.5 - position.z) * 3.0);
                position.xy += lerp(from, to, frac(along)) * 2.0 * _Jag * spread;
                output.flicker = 0.75 + 0.5 * Hash(float3(frame, 3.1, 5.9));
                output.positionRWS = TransformObjectToWorld(position);
                output.positionCS = TransformWorldToHClip(output.positionRWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }

            float4 Frag(Varyings input) : SV_Target
            {
                float3 view = GetWorldSpaceNormalizeViewDir(input.positionRWS);
                float3 normal = normalize(input.normalWS);
                float core = smoothstep(0.6, 0.98, saturate(dot(normal, view)));
                return float4(lerp(_EdgeColor.rgb, _CoreColor.rgb, core) * _Brightness * input.flicker, 1.0);
            }
            ENDHLSL
        }
    }
}
