using System.Collections.Generic;
using System.Linq;
using FrameBlast.Equipment;
using FrameBlast.Items;

namespace FrameBlast.UI
{
    /// <summary>作業台の「強化」。持っているカメラの部品の Lv を上げる</summary>
    public class UpgradeMode : TradeMode
    {
        readonly PlayerItems items;

        public override string Title => "強化";
        public override string Note => "カメラの部品の Lv を上げる。付けていない部品も強化できる";
        public override string EmptyText => "カメラの部品がありません。クラフトで作れます";
        public override UiSound DoneSound => UiSound.Upgrade;

        public UpgradeMode(PlayerItems items)
        {
            this.items = items;
        }

        public override void Collect(List<TradeEntry> entries)
        {
            foreach (OwnedPart part in items.Equipment.OwnedParts.OrderBy(p => p.Data.Slot)) entries.Add(CreateEntry(part));
        }

        TradeEntry CreateEntry(OwnedPart part)
        {
            int money = part.Data.MoneyFrom(part.Level);
            IReadOnlyList<ItemCost> costs = part.Data.CostsFrom(part.Level);
            EquipResult check = part.IsMaxLevel ? EquipResult.CannotLevelUp
                : !items.Wallet.CanPay(money) ? EquipResult.NotEnoughMoney
                : !items.Inventory.CanPay(costs) ? EquipResult.NotEnoughMaterials
                : EquipResult.Ok;
            return new TradeEntry
            {
                Item = part.Data,
                Caption = $"Lv{part.Level}",
                Equipped = items.Equipment.IsEquipped(part),
                Status = $"{EquipmentLabels.SlotName(part.Data.Slot)}　Lv{part.Level}{(part.IsMaxLevel ? "（最大）" : "")}",
                Effects = EquipmentLabels.EffectLines(part),
                Heading = part.IsMaxLevel ? "" : $"強化　Lv{part.Level} → Lv{part.Level + 1}",
                Money = money,
                Costs = costs,
                MaxCount = check == EquipResult.Ok ? 1 : 0,
                BlockedReason = EquipmentLabels.Message(check),
                ActionLabel = "強化する",
                Execute = _ => LevelUp(part),
            };
        }

        string LevelUp(OwnedPart part)
        {
            EquipResult result = items.Equipment.LevelUpPart(part);
            return result == EquipResult.Ok
                ? MessageText.Success($"「{part.Data.DisplayName}」が Lv{part.Level} になりました")
                : EquipmentLabels.Message(result);
        }
    }
}
