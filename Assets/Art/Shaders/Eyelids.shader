// 目を開けていくときの、上下のまぶた。画面いっぱいの Image に付ける。_Open が 0 で閉じて真っ暗、1 で全部開く
Shader "FrameBlast/UI/Eyelids"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _Color ("まぶたの色", Color) = (0.012, 0.01, 0.012, 1)
        _Open ("開き具合", Range(0, 1)) = 0
        _Curve ("端の細さ", Range(0, 1)) = 0.45
        _Softness ("ふちのぼけ", Range(0.01, 1)) = 0.35
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" }
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _Color;
            float _Open, _Curve, _Softness;

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            v2f vert(appdata_full v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord.xy * 2.0 - 1.0;
                o.color = v.color;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // 真ん中がいちばん大きく開き、左右の端ほど細い
                float gap = lerp(-_Softness, 1.05 + _Curve, _Open) - _Curve * i.uv.x * i.uv.x;
                float lid = smoothstep(gap, gap + _Softness, abs(i.uv.y));
                return fixed4(_Color.rgb, lid * i.color.a);
            }
            ENDCG
        }
    }
}
