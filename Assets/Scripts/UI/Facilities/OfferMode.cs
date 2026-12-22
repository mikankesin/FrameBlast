using System.Collections.Generic;
using FrameBlast.Equipment;
using FrameBlast.Items;

namespace FrameBlast.UI
{
    /// <summary>コインや素材と引き換えに手に入れる。お店の「買う」と、作業台の「クラフト」</summary>
    public class OfferMode : TradeMode
    {
        readonly PlayerItems items;
        readonly ItemOfferList offers;
        readonly string verb;
        readonly string doneText;

        public override string Title { get; }
        public override string Note { get; }
        public override string EmptyText => "今は何もありません";
        public override UiSound DoneSound { get; }

        /// <param name="verb">ボタンに出す動作。例：買う</param>
        /// <param name="doneText">できたときの文の終わり。例：買いました</param>
        /// <param name="doneSound">できたときの音</param>
        public OfferMode(string title, string note, string verb, string doneText, UiSound doneSound, ItemOfferList offers, PlayerItems items)
        {
            Title = title;
            Note = note;
            this.verb = verb;
            this.doneText = doneText;
            DoneSound = doneSound;
            this.offers = offers;
            this.items = items;
        }

        public override void Collect(List<TradeEntry> entries)
        {
            foreach (ItemOffer offer in offers.Offers) entries.Add(CreateEntry(offer));
        }

        TradeEntry CreateEntry(ItemOffer offer)
        {
            bool full = items.IsFull(offer.Item);
            int max = items.AffordableTimes(offer);
            string owned = offer.Item is CameraPartData ? (full ? "持っている" : "持っていない") : $"持っている数 {items.CountOf(offer.Item)}";
            return new TradeEntry
            {
                Item = offer.Item,
                Caption = full ? "入手済み" : $"{offer.Money:N0}",
                Status = $"{EquipmentLabels.KindName(offer.Item)}　{owned}",
                Effects = EquipmentLabels.EffectLines(offer.Item),
                Heading = "必要なもの",
                Money = offer.Money,
                Costs = offer.Costs,
                CanChooseCount = !(offer.Item is CameraPartData),
                MaxCount = max,
                BlockedReason = Reason(offer, full, max),
                ActionLabel = verb,
                Execute = times => Exchange(offer, times),
            };
        }

        string Reason(ItemOffer offer, bool full, int max)
        {
            if (full) return "もう持っています";
            if (max > 0) return "";
            return items.Wallet.CanPay(offer.Money) ? "素材が足りません" : "コインが足りません";
        }

        string Exchange(ItemOffer offer, int times)
        {
            if (!items.TryExchange(offer, times)) return "";
            int count = offer.Count * times;
            return MessageText.Success($"「{offer.Item.DisplayName}」を{(count > 1 ? $" {count} 個" : "")}{doneText}");
        }
    }
}
