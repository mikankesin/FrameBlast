using System.Collections.Generic;
using FrameBlast.Items;
using UnityEngine;

namespace FrameBlast.Saving
{
    /// <summary>マップに置いてあるアイテムの、拾ったかどうかをセーブに出し入れする。敵の落とし物は残さない</summary>
    public class PickupSaver
    {
        readonly Dictionary<string, ItemPickup> pickups = new Dictionary<string, ItemPickup>();

        /// <summary>今のシーンに置いてあるアイテムを集める。始まったときに 1 回作る</summary>
        public PickupSaver()
        {
            foreach (ItemPickup pickup in Object.FindObjectsByType<ItemPickup>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (!pickup.IsDropped) pickups[KeyOf(pickup)] = pickup;
            }
        }

        public void Capture(SaveData data)
        {
            foreach (KeyValuePair<string, ItemPickup> pair in pickups)
            {
                if (pair.Value != null && pair.Value.IsTaken) data.takenPickups.Add(new PickupSave { key = pair.Key, waitLeft = pair.Value.WaitLeft });
            }
        }

        public void Restore(SaveData data)
        {
            foreach (PickupSave save in data.takenPickups)
            {
                if (pickups.TryGetValue(save.key, out ItemPickup pickup)) pickup.RestoreTaken(save.waitLeft);
            }
        }

        /// <summary>置いた場所（cm）で見分ける。場所を動かしたアイテムは、まだ拾っていないことになる</summary>
        static string KeyOf(ItemPickup pickup)
        {
            Vector3 position = pickup.transform.position;
            return $"{Mathf.RoundToInt(position.x * 100f)}_{Mathf.RoundToInt(position.z * 100f)}";
        }
    }
}
