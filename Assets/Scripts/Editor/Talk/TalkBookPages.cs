using System.Collections.Generic;
using System.Linq;
using FrameBlast.Residents;
using UnityEditor;

namespace FrameBlast.EditorTools
{
    /// <summary>今のゲームの会話から、会話の表のシートを作る</summary>
    static class TalkBookPages
    {
        /// <param name="memos">前の表のメモ。同じセリフの行に残す（MemoKey で引く）</param>
        public static List<XlsxPage> Create(IReadOnlyList<ResidentData> residents, IEnumerable<FixedTextPage> fixedPages, IReadOnlyDictionary<string, string> memos)
        {
            string talkChoices = $"'{TalkBookFormat.NameSheet}'!$A$2:$A${residents.Count + 1}";
            List<XlsxPage> pages = residents.GroupBy(resident => resident.TalkSheet).Select(group => TalkPage(group.Key, group, memos, talkChoices)).ToList();
            pages.Add(NamePage(residents));
            pages.AddRange(fixedPages.Select(page => page.Create(memos)));
            pages.Add(HelpPage());
            return pages;
        }

        public static string MemoKey(string talk, string scene, string line) => $"{talk}\t{scene}\t{line}";

        static XlsxPage TalkPage(string name, IEnumerable<ResidentData> residents, IReadOnlyDictionary<string, string> memos, string talkChoices)
        {
            XlsxPage page = new XlsxPage(name,
                new[] { TalkBookFormat.TalkColumn, TalkBookFormat.SceneColumn, TalkBookFormat.LineColumn, TalkBookFormat.MemoColumn },
                new[] { 30f, 20f, 72f, 36f });
            page.Choices["A"] = talkChoices;
            page.Choices["B"] = $"\"{string.Join(",", TalkScene.All.Select(scene => scene.Label))}\"";
            bool isShaded = false;
            foreach (ResidentData resident in residents)
            {
                SerializedObject data = new SerializedObject(resident);
                foreach (TalkScene scene in TalkScene.All)
                    foreach (string line in Read(data, scene))
                    {
                        memos.TryGetValue(MemoKey(resident.TalkName, scene.Label, line), out string memo);
                        page.Rows.Add(new XlsxPageRow(new[] { resident.TalkName, scene.Label, line, memo ?? "" }, isShaded));
                    }
                isShaded = !isShaded;
            }
            return page;
        }

        static XlsxPage NamePage(IEnumerable<ResidentData> residents)
        {
            XlsxPage page = new XlsxPage(TalkBookFormat.NameSheet,
                new[] { TalkBookFormat.TalkColumn, TalkBookFormat.NameColumn, TalkBookFormat.WishColumn },
                new[] { 30f, 24f, 44f });
            foreach (ResidentData resident in residents)
                page.Rows.Add(new XlsxPageRow(new[] { resident.TalkName, resident.DisplayName, resident.Wish.Label ?? "" }, false));
            return page;
        }

        static XlsxPage HelpPage()
        {
            XlsxPage page = new XlsxPage(TalkBookFormat.HelpSheet, new[] { "すること", "やり方" }, new[] { 26f, 110f });
            void Add(string title, string text) => page.Rows.Add(new XlsxPageRow(new[] { title, text }, false));
            Add("セリフを直す", "セリフの列を書き換えて保存する。Unity を開いていれば、数秒でゲームに入る。\nスプレッドシートで直したときは、1〜2 分かかることがある。急ぐときは、タブを閉じると早く届く。");
            Add("セリフを増やす", "行を足して、話・場面・セリフを書く。1 行が、画面 1 回分になる。\n話と場面を空けておくと、すぐ上の行と同じになる。上の行から順に話す。");
            Add("セリフを減らす", "その行を消す。");
            Add("文の途中で改行する", "Alt + Enter（Mac の Excel は Option + Return、スプレッドシートは Ctrl + Enter）。");
            Add("長さのめやす", $"1 回分は {TalkBookFormat.LineLimit.Lines} 行まで。1 行は全角 {TalkBookFormat.LineLimit.Characters} 文字まで。超えると、Unity の Console に注意が出る。");
            Add("名前を変える", $"「{TalkBookFormat.NameSheet}」のシートの、{TalkBookFormat.NameColumn}を直す。");
            Add("クエストの文を直す", $"「{TalkBookFormat.QuestSheet}」のシートの、文と助言を直す。main は物語、req は頼みごと。助言は空でもよい。\n目的の数は変えられない（行き先や、できたかどうかの判定が付いているため）。");
            Add("紙芝居の文を直す", $"「{TalkBookFormat.PictureSheet}」のシートの文を直す。ダンジョンを 1 つクリアするごとに、1 話ずつ出る。絵の数は変えられない。");
            Add("変えないところ", "いちばん上の見出しと、「話」「クエスト」「書くところ」「絵」の列。どこに出す文かを、ここで見分けている。");
            Add("間違えたとき", "Unity の Console に、シートの名前と行の番号が赤く出る。直すまで、ゲームは前のまま変わらない。");
            Add("メモ", "自由に書いてよい。ゲームには出ない。");
            foreach (TalkScene scene in TalkScene.All) Add("場面：" + scene.Label, scene.Help + "。");
            return page;
        }

        static IEnumerable<string> Read(SerializedObject data, TalkScene scene)
        {
            SerializedProperty property = data.FindProperty(scene.Property);
            if (scene.IsSingle) return string.IsNullOrEmpty(property.stringValue) ? new string[0] : new[] { property.stringValue };
            return Enumerable.Range(0, property.arraySize).Select(i => property.GetArrayElementAtIndex(i).stringValue);
        }
    }
}
