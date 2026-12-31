using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace FrameBlast.EditorTools
{
    /// <summary>会話の表のメニュー（上のメニューの FrameBlast > 会話）</summary>
    static class TalkBookMenu
    {
        const string Root = "FrameBlast/会話/";

        static string BookPath => TalkBookSettings.instance.BookPath;

        [MenuItem(Root + "表をスプレッドシートで開く", priority = 0)]
        static void OpenSheet()
        {
            if (!File.Exists(BookPath) && !Write(null)) return;
            string url = GoogleDriveFile.SheetUrl(BookPath);
            if (url != null) Application.OpenURL(url);
            else Debug.LogWarning($"[会話] 表が Google ドライブにないか、まだ送っている途中です。「表を置く場所を変える…」で、ドライブのフォルダーを選んでください：{BookPath}");
        }

        [MenuItem(Root + "表を Excel で開く", priority = 1)]
        static void OpenExcel()
        {
            if (File.Exists(BookPath) || Write(null)) EditorUtility.OpenWithDefaultApp(BookPath);
        }

        [MenuItem(Root + "表のあるフォルダーを開く", priority = 2)]
        static void Reveal() => EditorUtility.RevealInFinder(BookPath);

        [MenuItem(Root + "表を今すぐ取り込む", priority = 20)]
        static void Import()
        {
            try
            {
                long ticks = TalkBookFile.TicksOf(BookPath);
                TalkBook.Import(TalkBookFile.Read(BookPath));
                TalkBookSettings.instance.MarkImported(ticks);
            }
            catch (Exception exception)
            {
                Debug.LogError($"[会話] 表を読めませんでした：{BookPath}\n{exception.Message}");
            }
        }

        [MenuItem(Root + "今のゲームの会話で、表を書き直す", priority = 21)]
        static void Rewrite()
        {
            if (!File.Exists(BookPath)) Write(null);
            else if (EditorUtility.DisplayDialog("表を書き直す", "表のセリフを、今のゲームの会話に置き換えます。メモは残りますが、自分で付けた色や列は消えます。\n前の表は「（前の内容）」を付けて、同じ場所に残します。", "書き直す", "やめる")) Write(TalkBookFile.Read(BookPath));
        }

        [MenuItem(Root + "表を置く場所を変える…", priority = 40)]
        static void Move()
        {
            string path = EditorUtility.SaveFilePanel("会話の表を置く場所（もうある表を選んでも、中身は消えません）", Path.GetDirectoryName(BookPath), Path.GetFileName(BookPath), "xlsx");
            if (string.IsNullOrEmpty(path)) return;
            TalkBookSettings.instance.SetBook(path);
            if (!File.Exists(path)) Write(null);
        }

        [MenuItem(Root + "表のあるフォルダーを開く", true)]
        [MenuItem(Root + "表を今すぐ取り込む", true)]
        static bool HasBook() => File.Exists(BookPath);

        static bool Write(byte[] oldBook)
        {
            try
            {
                byte[] book = TalkBook.Export(oldBook);
                if (oldBook != null) TalkBookFile.Write(Path.Combine(Path.GetDirectoryName(BookPath), Path.GetFileNameWithoutExtension(BookPath) + "（前の内容）.xlsx"), oldBook);
                TalkBookFile.Write(BookPath, book);
                TalkBookSettings.instance.MarkImported(TalkBookFile.TicksOf(BookPath));
                Debug.Log($"[会話] 表を書きました：{BookPath}");
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogError($"[会話] 表を書けませんでした。Excel で開いていたら、閉じてからもう一度やってください：{BookPath}\n{exception.Message}");
                return false;
            }
        }
    }
}
