using System;
using System.Collections.Generic;

namespace FrameBlast.Decorations
{
    /// <summary>写真 1 枚のデコ。フレーム 1 つと、その上に置いたスタンプや線（下から順）。そのままセーブに残る</summary>
    [Serializable]
    public class PhotoDecoration
    {
        public DecoFrame frame = new DecoFrame();
        public List<DecoMark> marks = new List<DecoMark>();

        public bool IsEmpty => frame.IsNone && marks.Count == 0;

        public PhotoDecoration Clone() => new PhotoDecoration { frame = frame.Clone(), marks = marks.ConvertAll(m => m.Clone()) };
    }
}
