using System;
using System.Collections.Generic;
using UnityEngine;

namespace FrameBlast.Items
{
    /// <summary>プレイヤーが持っている素材と、その数。カメラの部品とフレームは PlayerEquipment が持つ</summary>
    [DisallowMultipleComponent]
    public class PlayerInventory : MonoBehaviour
    {
        readonly Dictionary<MaterialItemData, int> counts = new Dictionary<MaterialItemData, int>();

        /// <summary>素材の数が変わったとき</summary>
        public event Action Changed;

        /// <summary>1 つ以上持っている素材</summary>
        public IReadOnlyCollection<MaterialItemData> Materials => counts.Keys;

        public int CountOf(MaterialItemData material) => counts.TryGetValue(material, out int count) ? count : 0;

        public void Add(MaterialItemData material, int count)
        {
            if (material == null || count <= 0) return;
            counts[material] = CountOf(material) + count;
            Changed?.Invoke();
        }

        /// <summary>必要な素材がそろっているか</summary>
        public bool CanPay(IReadOnlyList<ItemCost> costs)
        {
            foreach (ItemCost cost in costs) if (CountOf(cost.Material) < cost.Count) return false;
            return true;
        }

        /// <summary>素材を使う。足りなければ、何も使わずに false</summary>
        public bool TryPay(IReadOnlyList<ItemCost> costs)
        {
            if (!CanPay(costs)) return false;
            foreach (ItemCost cost in costs)
            {
                int left = CountOf(cost.Material) - cost.Count;
                if (left > 0) counts[cost.Material] = left;
                else counts.Remove(cost.Material);
            }
            Changed?.Invoke();
            return true;
        }
    }
}
