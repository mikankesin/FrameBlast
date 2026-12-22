using System.Collections.Generic;
using FrameBlast.Items;
using FrameBlast.Photography;

namespace FrameBlast.UI
{
    /// <summary>お店の「写真を売る」。手札の写真をコインにする</summary>
    public class SellPhotoMode : TradeMode
    {
        readonly PhotoSeller seller;

        public override string Title => "写真を売る";
        public override string Note => "撮った写真をコインにできる。写りが良いほど、高く売れる";
        public override string EmptyText => "売れる写真がありません。撮ってくると、ここに並びます";
        public override UiSound DoneSound => UiSound.Trade;

        public SellPhotoMode(PhotoSeller seller)
        {
            this.seller = seller;
        }

        public override void Collect(List<TradeEntry> entries)
        {
            PhotoAlbum album = seller.Album;
            foreach (Photo photo in album.Photos)
            {
                if (!seller.CanSell(photo)) continue;
                int price = seller.PriceOf(photo);
                float rate = seller.RateOf(photo.Subject);
                entries.Add(new TradeEntry
                {
                    Photo = photo,
                    Caption = $"{price} コイン",
                    Status = $"手札　{album.Photos.Count} / {album.Capacity} 枚",
                    Effects = rate < 0.995f
                        ? $"続けて売ったので、値段が {rate * 100f:0}% に下がっている。時間がたつと戻る"
                        : "",
                    Heading = "もらえるコイン",
                    Money = price,
                    MoneyIsGain = true,
                    MaxCount = 1,
                    ActionLabel = "売る",
                    Execute = _ => Sell(photo, price),
                });
            }
        }

        string Sell(Photo photo, int price)
        {
            if (!seller.TrySell(photo)) return "";
            return MessageText.Success($"「{photo.Subject.DisplayName}」の写真を売って、{price:N0} コインもらいました");
        }
    }
}
