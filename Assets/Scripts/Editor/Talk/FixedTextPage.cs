using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;

namespace FrameBlast.EditorTools
{
    /// <summary>
    /// 行の数が決まっている文のシート（クエスト・紙芝居）。左の列で、どの文かを見分ける。
    /// 行を足したり消したりしても、ゲームの目的や絵の数は変わらない。
    /// </summary>
    sealed class FixedTextPage
    {
        /// <summary>1 行。Texts は、その行に書けるところがなければ null</summary>
        sealed class Row
        {
            public string[] Keys;
            public FixedText[] Texts;
            public bool IsShaded;
        }

        public string Name { get; }

        readonly string[] keyHeaders;
        readonly string[] textHeaders;
        readonly float[] widths;
        readonly List<Row> rows = new List<Row>();

        public FixedTextPage(string name, string[] keyHeaders, string[] textHeaders, float[] widths)
        {
            Name = name;
            this.keyHeaders = keyHeaders;
            this.textHeaders = textHeaders;
            this.widths = widths;
        }

        public void Add(string[] keys, FixedText[] texts, bool isShaded) => rows.Add(new Row { Keys = keys, Texts = texts, IsShaded = isShaded });

        string MemoKey(string[] keys) => $"{Name}\t{string.Join("\t", keys)}";

        public XlsxPage Create(IReadOnlyDictionary<string, string> memos)
        {
            XlsxPage page = new XlsxPage(Name, keyHeaders.Concat(textHeaders).Append(TalkBookFormat.MemoColumn).ToArray(), widths);
            foreach (Row row in rows)
            {
                memos.TryGetValue(MemoKey(row.Keys), out string memo);
                page.Rows.Add(new XlsxPageRow(row.Keys.Concat(row.Texts.Select(Current)).Append(memo ?? "").ToArray(), row.IsShaded));
            }
            return page;
        }

        static string Current(FixedText text) => text == null ? "" : new SerializedObject(text.Target).FindProperty(text.Path).stringValue;

        /// <summary>シートを読んで、入れる文を content.Texts に足す</summary>
        public void Read(IEnumerable<XlsxSheet> sheets, TalkBookContent content)
        {
            HashSet<Row> found = new HashSet<Row>();
            bool hasSheet = false;
            foreach (XlsxSheet sheet in sheets)
            {
                Func<string, int> columnOf = sheet.FindHeaders(out int header);
                if (!keyHeaders.Concat(textHeaders).All(title => columnOf(title) >= 0)) continue;
                hasSheet = true;
                foreach (int number in sheet.Rows.Keys.Where(number => number > header))
                {
                    string[] keys = keyHeaders.Select(title => sheet.Cell(number, columnOf(title)).Trim()).ToArray();
                    string[] texts = textHeaders.Select(title => sheet.Cell(number, columnOf(title)).Trim()).ToArray();
                    if (keys.Concat(texts).All(cell => cell.Length == 0)) continue;

                    string place = $"シート「{sheet.Name}」の {number} 行目";
                    Row row = rows.FirstOrDefault(one => one.Keys.SequenceEqual(keys));
                    if (row == null) content.Errors.Add($"{place}：「{string.Join("・", keys)}」は、ゲームにありません（この表では、行を増やせません）");
                    else if (!found.Add(row)) content.Errors.Add($"{place}：「{string.Join("・", keys)}」が 2 回出てきます");
                    else ReadRow(place, row, texts, content);

                    string memo = sheet.Cell(number, columnOf(TalkBookFormat.MemoColumn)).Trim();
                    if (memo.Length > 0) content.Memos[MemoKey(keys)] = memo;
                }
            }

            if (!hasSheet) content.Warnings.Add($"シート「{Name}」が見つからないので、前のままにしました");
            else foreach (Row row in rows.Where(row => !found.Contains(row))) content.Warnings.Add($"シート「{Name}」に「{string.Join("・", row.Keys)}」の行がないので、前のままにしました");
        }

        void ReadRow(string place, Row row, string[] texts, TalkBookContent content)
        {
            for (int i = 0; i < texts.Length; i++)
            {
                FixedText text = row.Texts[i];
                if (text == null)
                {
                    if (texts[i].Length > 0) content.Warnings.Add($"{place}：この行の「{textHeaders[i]}」は、ゲームに出ません");
                    continue;
                }
                if (texts[i].Length == 0 && !text.CanBeEmpty)
                {
                    content.Errors.Add($"{place}：「{textHeaders[i]}」が空です");
                    continue;
                }
                if (!text.Limit.Fits(texts[i])) content.Warnings.Add($"{place}：「{textHeaders[i]}」が長くて、枠からはみ出しそうです（{text.Limit.Lines} 行・1 行に全角 {text.Limit.Characters} 文字まで）");
                content.Texts.Add(new KeyValuePair<FixedText, string>(text, texts[i]));
            }
        }
    }
}
