using FrameBlast.Equipment;
using FrameBlast.Items;
using FrameBlast.Photography;

namespace FrameBlast.UI
{
    /// <summary>持ち物・お店・作業台の画面に並ぶもの 1 つ。アイテムか写真のどちらか</summary>
    public readonly struct InventoryEntry
    {
        /// <summary>アイテム。写真のときは null</summary>
        public readonly ItemData Item;
        /// <summary>写真。アイテムのときは null</summary>
        public readonly Photo Photo;
        /// <summary>絵の下に出す文字（数や Lv）</summary>
        public readonly string Caption;
        /// <summary>今付けているか</summary>
        public readonly bool Equipped;
        /// <summary>カメラの部品なら、その部品。ほかは null</summary>
        public readonly OwnedPart Part;

        public InventoryEntry(ItemData item, string caption, bool equipped = false, OwnedPart part = null)
        {
            Item = item;
            Photo = null;
            Caption = caption;
            Equipped = equipped;
            Part = part;
        }

        public InventoryEntry(Photo photo, string caption)
        {
            Item = null;
            Photo = photo;
            Caption = caption;
            Equipped = false;
            Part = null;
        }
    }
}
