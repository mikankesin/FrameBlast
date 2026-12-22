using System.Collections.Generic;
using System.Linq;
using FrameBlast.Items;

namespace FrameBlast.UI
{
    /// <summary>お店の「素材を売る」。持っている素材をコインにする</summary>
    public class SellMaterialMode : TradeMode
    {
        readonly PlayerItems items;

        public override string Title => "素材を売る";
        public override string Note => "集めた素材をコインにできる";
        public override string EmptyText => "売れる素材がありません";
        public override UiSound DoneSound => UiSound.Trade;

        public SellMaterialMode(PlayerItems items)
        {
            this.items = items;
        }

        public override void Collect(List<TradeEntry> entries)
        {
            IEnumerable<MaterialItemData> materials = items.Inventory.Items.OfType<MaterialItemData>()
                .Where(m => m.SellPrice > 0).OrderByDescending(m => m.Rarity).ThenBy(m => m.Id);
            foreach (MaterialItemData material in materials)
            {
                int owned = items.Inventory.CountOf(material);
                entries.Add(new TradeEntry
                {
                    Item = material,
                    Caption = owned.ToString(),
                    Status = $"素材　持っている数 {owned}",
                    Heading = "もらえるコイン",
                    Money = material.SellPrice,
                    MoneyIsGain = true,
                    CanChooseCount = true,
                    MaxCount = owned,
                    ActionLabel = "売る",
                    Execute = count => Sell(material, count),
                });
            }
        }

        string Sell(MaterialItemData material, int count)
        {
            if (!items.TrySell(material, count)) return "";
            return MessageText.Success($"「{material.DisplayName}」を {count} 個売って、{material.SellPrice * count:N0} コインもらいました");
        }
    }
}
