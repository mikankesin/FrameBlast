using System;
using UnityEngine;

namespace FrameBlast.Equipment
{
    /// <summary>カメラの部品の効果 1 つ。強化の段階（Lv）ごとに値を持つ</summary>
    [Serializable]
    public class PartEffect
    {
        [Tooltip("変わる能力")]
        [SerializeField] PlayerStat stat;
        [Tooltip("Lv1 から順に、足す値。割合は 0.1 = +10%、手札の枚数は枚数。足りない段階は最後の値を使う")]
        [SerializeField] float[] values = { 0.1f };

        public PlayerStat Stat => stat;

        /// <param name="level">強化の段階（1 から）</param>
        public float ValueAt(int level)
        {
            if (values == null || values.Length == 0) return 0f;
            return values[Mathf.Clamp(level - 1, 0, values.Length - 1)];
        }
    }
}
