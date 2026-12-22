using System;
using System.Collections.Generic;
using UnityEngine;

namespace FrameBlast.Items
{
    /// <summary>プレイヤーが持っている素材・回復アイテムと、その数。カメラの部品とフレームは PlayerEquipment が持つ</summary>
    [DisallowMultipleComponent]
    public class PlayerInventory : MonoBehaviour
    {
        readonly Dictionary<StackableItemData, int> counts = new Dictionary<StackableItemData, int>();

        /// <summary>持っている数が変わったとき</summary>
        public event Action Changed;

        /// <summary>1 つ以上持っているもの</summary>
        public IReadOnlyCollection<StackableItemData> Items => counts.Keys;

        public int CountOf(StackableItemData item) => counts.TryGetValue(item, out int count) ? count : 0;

        public void Add(StackableItemData item, int count)
        {
            if (item == null || count <= 0) return;
            counts[item] = CountOf(item) + count;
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

        /// <summary>1 種類を手放す。足りなければ、何も減らさずに false</summary>
        public bool TryTake(StackableItemData item, int count)
        {
            if (count <= 0 || CountOf(item) < count) return false;
            Remove(item, count);
            Changed?.Invoke();
            return true;
        }

        void Remove(StackableItemData item, int count)
        {
            int left = CountOf(item) - count;
            if (left > 0) counts[item] = left;
            else counts.Remove(item);
        }
    }
}
