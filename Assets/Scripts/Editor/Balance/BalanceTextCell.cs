using System;
using UnityEngine.UIElements;

namespace FrameBlast.EditorTools
{
    /// <summary>見るだけの文字の欄。ほかの数字が変わったら、書き直す</summary>
    sealed class BalanceTextCell : Label
    {
        Func<string> source;

        public BalanceTextCell(BalanceTracker tracker)
        {
            AddToClassList("balance-text");
            RegisterCallback<AttachToPanelEvent>(_ => tracker.MarksChanged += Refresh);
            RegisterCallback<DetachFromPanelEvent>(_ => tracker.MarksChanged -= Refresh);
        }

        public void Show(Func<string> text)
        {
            source = text;
            Refresh();
        }

        void Refresh()
        {
            if (source != null) text = source();
        }
    }
}
