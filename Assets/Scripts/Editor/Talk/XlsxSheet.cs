using System;
using System.Collections.Generic;
using System.Linq;

namespace FrameBlast.EditorTools
{
    /// <summary>Excel のシート 1 枚の中身。文字だけを扱う</summary>
    sealed class XlsxSheet
    {
        public string Name { get; }
        /// <summary>行の番号（1 から）ごとの、左からの文字</summary>
        public SortedDictionary<int, List<string>> Rows { get; } = new SortedDictionary<int, List<string>>();

        public XlsxSheet(string name)
        {
            Name = name;
        }

        /// <summary>いちばん上の行を見出しとして、見出しの言葉から列の番号を引けるようにする（なければ -1）</summary>
        public Func<string, int> FindHeaders(out int header)
        {
            header = Rows.Count > 0 ? Rows.Keys.First() : 0;
            List<string> titles = Rows.Count > 0 ? Rows[header].Select(cell => cell.Trim()).ToList() : new List<string>();
            return title => titles.IndexOf(title);
        }

        public string Cell(int row, int column)
        {
            return Rows.TryGetValue(row, out List<string> cells) && column >= 0 && column < cells.Count ? cells[column] ?? "" : "";
        }
    }
}
