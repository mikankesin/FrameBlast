// 色はそのままに、透明度だけを「不透明」にする。写真の画像を写し取ったあとに使う（PhotoImagePass）。
// 画面の絵には、炎や水などを描いたところに透明度が残っていて、そのままだと写真のその部分が透けてしまう。
Shader "FrameBlast/OpaqueAlpha"
{
    SubShader
    {
        Pass
        {
            Name "OpaqueAlpha"
            Cull Off
            ZWrite Off
            ZTest Always
            Blend Off
            ColorMask A

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag

            // 画面全体をおおう三角形を、頂点の番号だけで作る
            float4 Vert(uint id : SV_VertexID) : SV_POSITION
            {
                float2 uv = float2((id << 1) & 2, id & 2);
                return float4(uv * 2.0 - 1.0, 0.0, 1.0);
            }

            float4 Frag() : SV_Target
            {
                return float4(0.0, 0.0, 0.0, 1.0);
            }
            ENDHLSL
        }
    }
}
