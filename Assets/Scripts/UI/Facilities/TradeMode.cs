using System.Collections.Generic;

namespace FrameBlast.UI
{
    /// <summary>お店と作業台でできること 1 つ（買う・売る・クラフト・強化・合成）。並べるものと、押したときの動きを決める</summary>
    public abstract class TradeMode
    {
        /// <summary>タブに出す名前</summary>
        public abstract string Title { get; }
        /// <summary>見出しの横に出す説明</summary>
        public abstract string Note { get; }
        /// <summary>並べるものがないときに出す文字</summary>
        public abstract string EmptyText { get; }
        /// <summary>できたときの音</summary>
        public abstract UiSound DoneSound { get; }

        /// <summary>今並べるものを entries に足す</summary>
        public abstract void Collect(List<TradeEntry> entries);
    }
}
