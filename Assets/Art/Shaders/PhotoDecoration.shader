// 写真に、スタンプ・ペンの線・フレームを描く（DecoPainter）。頂点の位置は、写真の左下を (0, 0)、右上を (1, 1) とする。
Shader "FrameBlast/PhotoDecoration"
{
    Properties
    {
        _Picture("絵・柄", 2D) = "white" {}
        _BaseColor("地の色・線の色", Color) = (1, 1, 1, 1)
        _PatternColor("柄の色", Color) = (1, 1, 1, 1)
        _FrameShape("フレームの太さ・角の丸み・波か・写真の横 ÷ 縦", Vector) = (0.08, 0.06, 0, 1.5)
    }

    HLSLINCLUDE
    #pragma target 4.5
    #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"

    TEXTURE2D(_Picture);
    SAMPLER(sampler_Picture);
    float4 _BaseColor;
    float4 _PatternColor;
    float4 _FrameShape;

    struct Attributes
    {
        float3 position : POSITION;
        float3 uv : TEXCOORD0;
    };

    struct Varyings
    {
        float4 positionCS : SV_POSITION;
        float3 uv : TEXCOORD0;
    };

    Varyings Vert(Attributes input)
    {
        Varyings output;
        float2 position = input.position.xy * 2.0 - 1.0;
        #if UNITY_UV_STARTS_AT_TOP
        position.y = -position.y;
        #endif
        output.positionCS = float4(position, 0.5, 1.0);
        output.uv = input.uv;
        return output;
    }
    ENDHLSL

    SubShader
    {
        Cull Off
        ZWrite Off
        ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask RGB

        // 絵をそのまま重ねる
        Pass
        {
            Name "Picture"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            float4 Frag(Varyings input) : SV_Target
            {
                return SAMPLE_TEXTURE2D(_Picture, sampler_Picture, input.uv.xy);
            }
            ENDHLSL
        }

        // 端の丸い線。uv は、線の太さの半分を 1 とした、始まりからの位置（xy）と長さ（z）
        Pass
        {
            Name "Stroke"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            float4 Frag(Varyings input) : SV_Target
            {
                float distance = length(input.uv.xy - float2(clamp(input.uv.x, 0.0, input.uv.z), 0.0));
                float width = max(fwidth(input.uv.y) + fwidth(input.uv.x), 1e-5) * 0.7;
                return float4(_BaseColor.rgb, saturate((1.0 - distance) / width + 0.5));
            }
            ENDHLSL
        }

        // ふちだけを、柄で塗る。内側は、角の丸い四角か、波の形に抜く
        Pass
        {
            Name "Frame"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            // 柄を並べる数（写真の縦に）
            static const float Tiles = 10.0;
            // 波の 1 つの幅
            static const float WaveLength = 0.1;

            float RoundBox(float2 p, float2 halfSize, float radius)
            {
                float2 q = abs(p) - halfSize + radius;
                return length(max(q, 0.0)) + min(max(q.x, q.y), 0.0) - radius;
            }

            float4 Frag(Varyings input) : SV_Target
            {
                float width = _FrameShape.x;
                float aspect = _FrameShape.w;
                float2 p = (input.uv.xy - 0.5) * float2(aspect, 1.0);
                float2 inner = float2(aspect, 1.0) * 0.5 - width;
                float radius = min(_FrameShape.y, inner.y);
                // 内側なら負、ふちの上なら正
                float outside = RoundBox(p, inner, radius);

                if (_FrameShape.z > 0.5)
                {
                    // 内側の辺に沿って丸を並べて、レースのようにする。両端で切れないように、辺の長さで割り切れる幅にする
                    float2 count = max(round(inner * 2.0 / WaveLength), 1.0);
                    float2 step2 = inner * 2.0 / count;
                    float2 cell = (floor((p + inner) / step2) + 0.5) * step2 - inner;
                    cell = clamp(cell, -inner + step2 * 0.5, inner - step2 * 0.5);
                    float sideways = length(float2(p.x - cell.x, abs(p.y) - inner.y)) - step2.x * 0.5;
                    float upright = length(float2(abs(p.x) - inner.x, p.y - cell.y)) - step2.y * 0.5;
                    outside = max(RoundBox(p, inner, 0.0), -min(sideways, upright));
                }

                float pixel = max(fwidth(p.y), 1e-5);
                float onFrame = saturate(outside / pixel + 0.5);
                float4 tile = SAMPLE_TEXTURE2D(_Picture, sampler_Picture, input.uv.xy * float2(aspect, 1.0) * Tiles / 2.0);
                // 背景は、透けていても黒でもよい
                float pattern = tile.r * tile.a;
                float3 color = lerp(_BaseColor.rgb, _PatternColor.rgb, pattern);

                // 内側のふちに白い線を引いて、その外に細い影を落とす
                float stroke = saturate((0.009 - outside) / pixel + 0.5);
                color = lerp(color, float3(1, 1, 1), stroke);
                float shadow = saturate(1.0 + outside / 0.014) * 0.28 * (1.0 - onFrame);
                float alpha = onFrame + shadow;
                return float4(color * onFrame / max(alpha, 1e-4), alpha);
            }
            ENDHLSL
        }
    }
}
