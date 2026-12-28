using System;
using FrameBlast.Items;
using UnityEngine;

namespace FrameBlast.Residents
{
    /// <summary>頼みごとのお礼 1 種類</summary>
    [Serializable]
    public class ResidentReward
    {
        [SerializeField] ItemData item;
        [SerializeField, Min(1)] int count = 1;

        public ItemData Item => item;
        public int Count => count;
    }
}
