using System;
using System.Collections.Generic;
using FrameBlast.Items;
using UnityEngine;

namespace FrameBlast.Equipment
{
    /// <summary>カメラの部品を 1 段階強化するのに必要な素材</summary>
    [Serializable]
    public class PartUpgrade
    {
        [SerializeField] ItemCost[] costs = new ItemCost[0];

        public IReadOnlyList<ItemCost> Costs => costs;
    }
}
