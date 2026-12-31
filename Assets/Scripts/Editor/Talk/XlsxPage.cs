using System.Collections.Generic;

namespace FrameBlast.EditorTools
{
    /// <summary>書き出すシート 1 枚。中身と、列の幅・選択肢</summary>
    sealed class XlsxPage
    {
        public string Name { get; }
        public string[] Headers { get; }
        /// <summary>列の幅（半角の文字数）</summary>
        public float[] Widths { get; }
        public List<XlsxPageRow> Rows { get; } = new List<XlsxPageRow>();
        /// <summary>選択肢から選ばせる列（A, B…）と、選択肢の式</summary>
        public Dictionary<string, string> Choices { get; } = new Dictionary<string, string>();

        public XlsxPage(string name, string[] headers, float[] widths)
        {
            Name = name;
            Headers = headers;
            Widths = widths;
        }
    }

    /// <summary>書き出す行 1 つ。話が変わるところで、背景の色を替える</summary>
    readonly struct XlsxPageRow
    {
        public readonly string[] Cells;
        public readonly bool IsShaded;

        public XlsxPageRow(string[] cells, bool isShaded)
        {
            Cells = cells;
            IsShaded = isShaded;
        }
    }
}
