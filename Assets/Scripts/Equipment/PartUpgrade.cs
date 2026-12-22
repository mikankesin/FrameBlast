using System;
using System.Collections.Generic;
using FrameBlast.Items;
using UnityEngine;

namespace FrameBlast.Equipment
{
    /// <summary>カメラの部品を 1 段階強化するのに必要なコインと素材</summary>
    [Serializable]
    public class PartUpgrade
    {
        [Tooltip("必要なコイン")]
        [SerializeField, Min(0)] int money;
        [SerializeField] ItemCost[] costs = new ItemCost[0];

        public int Money => money;
        public IReadOnlyList<ItemCost> Costs => costs;
    }
}
