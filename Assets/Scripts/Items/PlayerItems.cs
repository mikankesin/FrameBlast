using FrameBlast.Equipment;
using UnityEngine;

namespace FrameBlast.Items
{
    /// <summary>
    /// どの種類のアイテムも同じように、手に入れる・交換する・売るための窓口。
    /// 素材と回復アイテムは PlayerInventory、カメラの部品とフレームは PlayerEquipment、コインは PlayerWallet が持つ。
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PlayerInventory), typeof(PlayerEquipment), typeof(PlayerWallet))]
    public class PlayerItems : MonoBehaviour
    {
        /// <summary>1 回の操作で交換できる数の上限</summary>
        const int MaxTimes = 99;

        public PlayerInventory Inventory { get; private set; }
        public PlayerEquipment Equipment { get; private set; }
        public PlayerWallet Wallet { get; private set; }

        void Awake()
        {
            Inventory = GetComponent<PlayerInventory>();
            Equipment = GetComponent<PlayerEquipment>();
            Wallet = GetComponent<PlayerWallet>();
        }

        public int CountOf(ItemData item)
        {
            switch (item)
            {
                case StackableItemData stackable: return Inventory.CountOf(stackable);
                case FrameData frame: return Equipment.CountOf(frame);
                case CameraPartData part: return Equipment.Owns(part) ? 1 : 0;
                default: return 0;
            }
        }

        public void Add(ItemData item, int count)
        {
            switch (item)
            {
                case StackableItemData stackable:
                    Inventory.Add(stackable, count);
                    break;
                case FrameData frame:
                    for (int i = 0; i < count; i++) Equipment.AddFrame(frame);
                    break;
                case CameraPartData part:
                    Equipment.AddPart(part);
                    break;
            }
        }

        /// <summary>もう持っていて、これ以上は持てないか（カメラの部品は 1 つずつ）</summary>
        public bool IsFull(ItemData item) => item is CameraPartData part && Equipment.Owns(part);

        /// <summary>今のコインと素材で、offer を何回分交換できるか</summary>
        public int AffordableTimes(ItemOffer offer)
        {
            if (IsFull(offer.Item)) return 0;
            int times = offer.Item is CameraPartData ? 1 : MaxTimes;
            if (offer.Money > 0) times = Mathf.Min(times, Wallet.Money / offer.Money);
            foreach (ItemCost cost in offer.Costs) times = Mathf.Min(times, Inventory.CountOf(cost.Material) / cost.Count);
            return times;
        }

        /// <summary>コインと素材を払って、offer を times 回分手に入れる。できなければ、何も払わずに false</summary>
        public bool TryExchange(ItemOffer offer, int times)
        {
            if (times <= 0 || times > AffordableTimes(offer)) return false;
            Wallet.TryPay(offer.Money * times);
            Inventory.TryPay(offer.Costs, times);
            Add(offer.Item, offer.Count * times);
            return true;
        }

        /// <summary>素材を売ってコインにする。売れなければ false</summary>
        public bool TrySell(MaterialItemData material, int count)
        {
            if (material.SellPrice <= 0 || !Inventory.TryTake(material, count)) return false;
            Wallet.Add(material.SellPrice * count);
            return true;
        }
    }
}
