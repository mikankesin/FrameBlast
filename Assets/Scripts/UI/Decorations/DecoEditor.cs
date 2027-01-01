using System;
using System.Collections.Generic;
using FrameBlast.Decorations;
using FrameBlast.Photography;

namespace FrameBlast.UI
{
    /// <summary>写真 1 枚のデコを変えていく。変えるたびに写真を描き直し、1 つずつ戻せるように覚えておく</summary>
    public class DecoEditor
    {
        /// <summary>戻せる回数</summary>
        const int HistoryLimit = 40;
        /// <summary>1 枚に置ける数（スタンプと線）</summary>
        const int MarkLimit = 80;

        readonly DecoSet set;
        readonly List<PhotoDecoration> history = new List<PhotoDecoration>();
        string lastStep;

        public DecoEditor(DecoSet set) => this.set = set;

        /// <summary>写真の見た目か、選んでいるものが変わったとき</summary>
        public event Action Changed;

        /// <summary>デコしている写真。なければ null</summary>
        public PhotoPicture Picture { get; private set; }
        public PhotoDecoration Current { get; private set; } = new PhotoDecoration();
        /// <summary>選んでいるスタンプ。なければ null</summary>
        public DecoMark Selected { get; private set; }
        public bool CanUndo => history.Count > 0;
        public bool IsFull => Current.marks.Count >= MarkLimit;

        /// <summary>picture のデコを始める。絵がなければ、始められない（null と同じ）</summary>
        public void Open(PhotoPicture picture)
        {
            Picture = picture?.Original != null ? picture : null;
            Current = Picture?.Decoration ?? new PhotoDecoration();
            Selected = null;
            history.Clear();
            lastStep = null;
            Changed?.Invoke();
        }

        /// <summary>変える前に呼び、今の様子を覚えておく。step が前と同じなら、続けて変えているとみなして、1 回分にまとめる</summary>
        public void Begin(string step = null)
        {
            if (step != null && step == lastStep) return;
            lastStep = step;
            if (history.Count >= HistoryLimit) history.RemoveAt(0);
            history.Add(Current.Clone());
        }

        /// <summary>続けて変えるのを終える。次は、別の 1 回分になる</summary>
        public void EndStep() => lastStep = null;

        /// <summary>変えたあとに呼び、写真を描き直す</summary>
        public void Apply()
        {
            if (Picture == null) return;
            Picture.Decorate(Current, set);
            Changed?.Invoke();
        }

        public void Undo()
        {
            if (!CanUndo) return;
            Current = history[history.Count - 1];
            history.RemoveAt(history.Count - 1);
            lastStep = null;
            Selected = null;
            Apply();
        }

        public void Clear()
        {
            if (Current.IsEmpty) return;
            Begin();
            Current = new PhotoDecoration();
            Selected = null;
            Apply();
        }

        public void Add(DecoMark mark)
        {
            Begin();
            Current.marks.Add(mark);
            Selected = mark.IsStroke ? null : mark;
            Apply();
        }

        public void RemoveSelected()
        {
            if (Selected == null) return;
            Begin();
            Current.marks.Remove(Selected);
            Selected = null;
            Apply();
        }

        /// <summary>選ぶスタンプを変える。選んだものは、いちばん上に出す</summary>
        public void Select(DecoMark mark)
        {
            if (mark == Selected) return;
            Selected = mark;
            lastStep = null;
            if (mark != null && Current.marks[Current.marks.Count - 1] != mark)
            {
                Begin();
                Current.marks.Remove(mark);
                Current.marks.Add(mark);
            }
            Apply();
        }

        public void SetFrame(DecoFrame frame, string step = null)
        {
            Begin(step);
            Current.frame = frame.Clone();
            Apply();
        }
    }
}
