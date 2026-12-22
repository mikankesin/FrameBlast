using UnityEngine;

namespace FrameBlast.Items
{
    /// <summary>珍しさごとの色と星の数</summary>
    public static class ItemRarityExtensions
    {
        static readonly Color[] colors =
        {
            new Color(0.80f, 0.84f, 0.90f),
            new Color(0.42f, 0.86f, 0.46f),
            new Color(0.33f, 0.66f, 1.00f),
            new Color(0.72f, 0.46f, 1.00f),
            new Color(1.00f, 0.74f, 0.26f),
        };

        public static Color Color(this ItemRarity rarity) => colors[(int)rarity];

        public static int Stars(this ItemRarity rarity) => (int)rarity + 1;
    }
}
