using System;
using System.Collections.Generic;
using UnityEngine;

namespace FrameBlast.Items
{
    /// <summary>コインや素材と引き換えに手に入るもの 1 つ。お店の商品と、作業台のレシピに使う</summary>
    [Serializable]
    public class ItemOffer
    {
        [Tooltip("手に入るもの（素材・カメラの部品・フレーム）")]
        [SerializeField] ItemData item;
        [Tooltip("1 回で手に入る数")]
        [SerializeField, Min(1)] int count = 1;
        [Tooltip("必要なコイン")]
        [SerializeField, Min(0)] int money;
        [Tooltip("必要な素材。お店の商品なら空")]
        [SerializeField] ItemCost[] costs = new ItemCost[0];

        public ItemData Item => item;
        public int Count => count;
        public int Money => money;
        public IReadOnlyList<ItemCost> Costs => costs;
    }
}
