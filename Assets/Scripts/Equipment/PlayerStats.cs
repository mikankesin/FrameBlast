using System;
using UnityEngine;

namespace FrameBlast.Equipment
{
    /// <summary>
    /// プレイヤーの今の能力（装備の効果の合計）。
    /// PlayerEquipment が書き込み、移動・撮影・攻撃などが読む。装備がなければ、すべて元の値のまま。
    /// </summary>
    [DisallowMultipleComponent]
    public class PlayerStats : MonoBehaviour
    {
        /// <summary>今の能力</summary>
        public StatSheet Current { get; private set; } = new StatSheet();

        /// <summary>能力が変わったとき</summary>
        public event Action Changed;

        public void Apply(StatSheet sheet)
        {
            Current = sheet;
            Changed?.Invoke();
        }
    }
}
