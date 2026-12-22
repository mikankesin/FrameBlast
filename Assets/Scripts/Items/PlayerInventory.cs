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

        /// <summary>必要な素材が、times 回分そろっているか</summary>
        public bool CanPay(IReadOnlyList<ItemCost> costs, int times = 1)
        {
            foreach (ItemCost cost in costs) if (CountOf(cost.Material) < cost.Count * times) return false;
            return true;
        }

        /// <summary>素材を times 回分使う。足りなければ、何も使わずに false</summary>
        public bool TryPay(IReadOnlyList<ItemCost> costs, int times = 1)
        {
            if (!CanPay(costs, times)) return false;
            foreach (ItemCost cost in costs) Remove(cost.Material, cost.Count * times);
            Changed?.Invoke();
            return true;
        }

        /// <summary>素材 1 種類を手放す。足りなければ、何も減らさずに false</summary>
        public bool TryTake(MaterialItemData material, int count)
        {
            if (count <= 0 || CountOf(material) < count) return false;
            Remove(material, count);
            Changed?.Invoke();
            return true;
        }

        void Remove(MaterialItemData material, int count)
        {
            int left = CountOf(material) - count;
            if (left > 0) counts[material] = left;
            else counts.Remove(material);
        }
    }
}
