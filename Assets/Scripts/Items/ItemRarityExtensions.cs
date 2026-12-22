using UnityEngine;

namespace FrameBlast.Items
{
    /// <summary>珍しさごとの色と星の数</summary>
    public static class ItemRarityExtensions
    {
        static readonly Color[] colors =
        {
            new Color(0.66f, 0.69f, 0.78f),
            new Color(0.38f, 0.80f, 0.60f),
            new Color(0.42f, 0.66f, 1.00f),
            new Color(0.76f, 0.52f, 1.00f),
            new Color(1.00f, 0.70f, 0.34f),
        };

        public static Color Color(this ItemRarity rarity) => colors[(int)rarity];

        public static int Stars(this ItemRarity rarity) => (int)rarity + 1;
    }
}
