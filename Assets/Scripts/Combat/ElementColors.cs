using UnityEngine;

namespace FrameBlast.Combat
{
    /// <summary>属性ごとの色。弾や手札の見た目で、属性がひと目でわかるようにそろえる</summary>
    public static class ElementColors
    {
        public static Color For(Element element)
        {
            switch (element)
            {
                case Element.Water: return new Color(0.25f, 0.55f, 1f);
                case Element.Fire: return new Color(1f, 0.45f, 0.1f);
                case Element.Thunder: return new Color(1f, 0.9f, 0.2f);
                case Element.Ice: return new Color(0.6f, 0.95f, 1f);
                case Element.Leaf: return new Color(0.35f, 0.88f, 0.3f);
                case Element.Gravity: return new Color(1f, 0.35f, 0.85f);
                // 無属性の白と見分けられるように、少し黄色くする
                case Element.Light: return new Color(1f, 0.93f, 0.62f);
                // 真っ黒では、暗い所で光も数字も見えないので、深い紫にする
                case Element.Shadow: return new Color(0.46f, 0.34f, 0.85f);
                default: return Color.white;
            }
        }
    }
}
