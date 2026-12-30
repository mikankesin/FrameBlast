using System;
using System.Collections.Generic;
using FrameBlast.Items;
using UnityEngine;

namespace FrameBlast.Equipment
{
    /// <summary>
    /// カメラの部品（レンズ・フィルム・ストラップ・カメラスキル）。
    /// 上がる能力と下がる能力を組み合わせて、遊び方に合わせて選べるようにする。
    /// </summary>
    [CreateAssetMenu(fileName = "CameraPart", menuName = "FrameBlast/カメラの部品")]
    public class CameraPartData : ItemData
    {
        [Tooltip("付ける場所")]
        [SerializeField] CameraPartSlot slot;
        [Tooltip("強化できる上限の Lv")]
        [SerializeField, Min(1)] int maxLevel = 3;
        [SerializeField] PartEffect[] effects = new PartEffect[0];
        [Tooltip("強化に必要なコインと素材。Lv1 → 2、Lv2 → 3 の順")]
        [SerializeField] PartUpgrade[] upgrades = new PartUpgrade[0];

        public CameraPartSlot Slot => slot;
        public int MaxLevel => maxLevel;
        public IReadOnlyList<PartEffect> Effects => effects;

        /// <summary>level から次の段階へ強化するのに必要な素材</summary>
        public IReadOnlyList<ItemCost> CostsFrom(int level) => UpgradeFrom(level)?.Costs ?? Array.Empty<ItemCost>();

        /// <summary>level から次の段階へ強化するのに必要なコイン</summary>
        public int MoneyFrom(int level) => UpgradeFrom(level)?.Money ?? 0;

        PartUpgrade UpgradeFrom(int level)
        {
            int index = level - 1;
            return index >= 0 && index < upgrades.Length ? upgrades[index] : null;
        }
    }
}
