using System;
using System.Collections.Generic;
using FrameBlast.Items;
using FrameBlast.Photography;

namespace FrameBlast.UI
{
    /// <summary>お店と作業台の画面に並ぶもの 1 つ。買う・売る・作る・強化する・合成するのどれも、この形にして画面に渡す</summary>
    public class TradeEntry
    {
        /// <summary>アイテム。写真のときは null</summary>
        public ItemData Item;
        /// <summary>写真。アイテムのときは null</summary>
        public Photo Photo;
        /// <summary>同じものかを見分けるためのもの</summary>
        public object Key { get => key ?? (Photo != null ? (object)Photo : Item); set => key = value; }
        object key;
        /// <summary>絵の下に出す文字（値段や Lv）</summary>
        public string Caption = "";
        /// <summary>今付けているか</summary>
        public bool Equipped;
        /// <summary>種類や、持っている数</summary>
        public string Status = "";
        public string Effects = "";

        /// <summary>必要なものの見出し</summary>
        public string Heading = "";
        /// <summary>1 回分のコイン</summary>
        public int Money;
        /// <summary>Money が、払うのではなく、もらえるコインか</summary>
        public bool MoneyIsGain;
        public IReadOnlyList<ItemCost> Costs = Array.Empty<ItemCost>();

        /// <summary>数を選んで、まとめてできるか</summary>
        public bool CanChooseCount;
        /// <summary>今できる回数。0 なら、できない</summary>
        public int MaxCount;
        /// <summary>できないときの理由</summary>
        public string BlockedReason = "";
        public string ActionLabel = "";
        /// <summary>選んだ回数だけ行い、画面に出す文字を返す</summary>
        public Func<int, string> Execute;
    }
}
