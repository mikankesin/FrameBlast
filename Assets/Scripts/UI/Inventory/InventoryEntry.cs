using FrameBlast.Equipment;
using FrameBlast.Items;

namespace FrameBlast.UI
{
    /// <summary>持ち物画面に並ぶもの 1 つ</summary>
    public readonly struct InventoryEntry
    {
        public readonly ItemData Item;
        /// <summary>絵の下に出す文字（数や Lv）</summary>
        public readonly string Caption;
        /// <summary>今付けているか</summary>
        public readonly bool Equipped;
        /// <summary>カメラの部品なら、その部品。ほかは null</summary>
        public readonly OwnedPart Part;

        public InventoryEntry(ItemData item, string caption, bool equipped = false, OwnedPart part = null)
        {
            Item = item;
            Caption = caption;
            Equipped = equipped;
            Part = part;
        }
    }
}
