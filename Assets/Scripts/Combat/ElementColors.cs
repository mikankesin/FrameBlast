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
                default: return new Color(0.9f, 0.9f, 0.9f);
            }
        }
    }
}
