using System;
using System.Collections.Generic;
using System.Linq;

namespace FrameBlast.EditorTools
{
    /// <summary>会話の表を読んだ結果。間違いは、シートと行の番号をつけて Errors に集める</summary>
    sealed class TalkBookContent
    {
        /// <summary>話の名前 → 場面 → セリフ</summary>
        public Dictionary<string, Dictionary<TalkScene, List<string>>> Talks { get; } = new Dictionary<string, Dictionary<TalkScene, List<string>>>();
        /// <summary>話の名前 → 画面に出る名前</summary>
        public Dictionary<string, string> Names { get; } = new Dictionary<string, string>();
        /// <summary>話の名前 → 頼みごとの文</summary>
        public Dictionary<string, string> Wishes { get; } = new Dictionary<string, string>();
        /// <summary>クエストと紙芝居の、入れる文</summary>
        public List<KeyValuePair<FixedText, string>> Texts { get; } = new List<KeyValuePair<FixedText, string>>();
        public Dictionary<string, string> Memos { get; } = new Dictionary<string, string>();
        public List<string> Errors { get; } = new List<string>();
        public List<string> Warnings { get; } = new List<string>();

        readonly HashSet<string> known;

        public TalkBookContent(IReadOnlyList<XlsxSheet> sheets, IEnumerable<string> knownTalks, IEnumerable<FixedTextPage> pages)
        {
            known = new HashSet<string>(knownTalks);
            foreach (XlsxSheet sheet in sheets)
            {
                Func<string, int> columnOf = sheet.FindHeaders(out int header);
                if (columnOf(TalkBookFormat.TalkColumn) < 0) continue;
                if (columnOf(TalkBookFormat.LineColumn) >= 0) ReadTalks(sheet, header, columnOf);
                else if (columnOf(TalkBookFormat.NameColumn) >= 0) ReadNames(sheet, header, columnOf);
            }
            if (Talks.Count == 0) Errors.Add($"セリフが 1 つも見つかりません。いちばん上の行に、「{TalkBookFormat.TalkColumn}」「{TalkBookFormat.SceneColumn}」「{TalkBookFormat.LineColumn}」の見出しがあるか確かめてください");
            foreach (KeyValuePair<string, Dictionary<TalkScene, List<string>>> talk in Talks)
                if (!talk.Value.Keys.Any(scene => scene.Label == TalkScene.Required))
                    Errors.Add($"「{talk.Key}」に、場面「{TalkScene.Required}」のセリフがありません");
            foreach (FixedTextPage page in pages) page.Read(sheets, this);
        }

        void ReadTalks(XlsxSheet sheet, int header, Func<string, int> columnOf)
        {
            int talkColumn = columnOf(TalkBookFormat.TalkColumn), sceneColumn = columnOf(TalkBookFormat.SceneColumn);
            int lineColumn = columnOf(TalkBookFormat.LineColumn), memoColumn = columnOf(TalkBookFormat.MemoColumn);
            if (sceneColumn < 0)
            {
                Errors.Add($"シート「{sheet.Name}」に、「{TalkBookFormat.SceneColumn}」の見出しがありません");
                return;
            }

            string talk = "", sceneLabel = "";
            foreach (int row in sheet.Rows.Keys.Where(row => row > header))
            {
                string place = $"シート「{sheet.Name}」の {row} 行目";
                string newTalk = sheet.Cell(row, talkColumn).Trim(), newScene = sheet.Cell(row, sceneColumn).Trim();
                string line = sheet.Cell(row, lineColumn).Trim();
                // 空けてあるところは、すぐ上の行と同じ
                if (newTalk.Length > 0 && newTalk != talk)
                {
                    talk = newTalk;
                    sceneLabel = "";
                }
                if (newScene.Length > 0) sceneLabel = newScene;
                if (line.Length == 0)
                {
                    if (newTalk.Length > 0 || newScene.Length > 0) Warnings.Add($"{place}：セリフが空なので、とばしました");
                    continue;
                }

                TalkScene scene = TalkScene.Find(sceneLabel);
                if (!known.Contains(talk)) Errors.Add($"{place}：話「{talk}」は、ゲームにありません");
                else if (scene == null) Errors.Add(sceneLabel.Length == 0 ? $"{place}：場面が書いてありません" : $"{place}：場面「{sceneLabel}」は、選べる場面にありません");
                else AddLine(place, talk, scene, line, sheet.Cell(row, memoColumn).Trim());
            }
        }

        void AddLine(string place, string talk, TalkScene scene, string line, string memo)
        {
            if (!Talks.TryGetValue(talk, out Dictionary<TalkScene, List<string>> scenes)) Talks[talk] = scenes = new Dictionary<TalkScene, List<string>>();
            if (!scenes.TryGetValue(scene, out List<string> lines)) scenes[scene] = lines = new List<string>();
            if (scene.IsSingle && lines.Count > 0) Errors.Add($"{place}：「{scene.Label}」は 1 行しか書けません");
            lines.Add(line);
            if (memo.Length > 0) Memos[TalkBookPages.MemoKey(talk, scene.Label, line)] = memo;

            TextLimit limit = TalkBookFormat.LineLimit;
            if (!limit.Fits(line)) Warnings.Add($"{place}：セリフが長くて、枠からはみ出しそうです（{limit.LinesOf(line)} 行分）");
        }

        void ReadNames(XlsxSheet sheet, int header, Func<string, int> columnOf)
        {
            int talkColumn = columnOf(TalkBookFormat.TalkColumn), nameColumn = columnOf(TalkBookFormat.NameColumn), wishColumn = columnOf(TalkBookFormat.WishColumn);
            foreach (int row in sheet.Rows.Keys.Where(row => row > header))
            {
                string place = $"シート「{sheet.Name}」の {row} 行目";
                string talk = sheet.Cell(row, talkColumn).Trim(), name = sheet.Cell(row, nameColumn).Trim();
                if (talk.Length == 0 && name.Length == 0) continue;
                if (!known.Contains(talk)) Errors.Add($"{place}：話「{talk}」は、ゲームにありません");
                else if (Names.ContainsKey(talk)) Errors.Add($"{place}：話「{talk}」が 2 回出てきます");
                else if (name.Length == 0) Errors.Add($"{place}：{TalkBookFormat.NameColumn}が空です");
                else
                {
                    Names[talk] = name;
                    if (wishColumn >= 0) Wishes[talk] = sheet.Cell(row, wishColumn).Trim();
                }
            }
        }
    }
}
