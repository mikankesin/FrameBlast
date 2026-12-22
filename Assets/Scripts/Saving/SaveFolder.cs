using System.IO;
using UnityEngine;

namespace FrameBlast.Saving
{
    /// <summary>セーブを入れるフォルダー。タイトル画面とゲームの中で、同じ場所を使う</summary>
    public static class SaveFolder
    {
        /// <summary>セーブのフォルダー（save.json がある）</summary>
        public static string Root => Path.Combine(Application.persistentDataPath, "Save");
        /// <summary>写真の絵のフォルダー</summary>
        public static string Photos => Path.Combine(Root, "Photos");

        /// <summary>セーブを全部消す。消せなければ例外を出し、セーブはそのまま残る</summary>
        public static void Delete()
        {
            // 途中で失敗して半分だけ残らないように、先に名前を変えてから消す
            string trash = Root + "_deleting";
            if (Directory.Exists(trash)) Directory.Delete(trash, true);
            if (!Directory.Exists(Root)) return;
            Directory.Move(Root, trash);
            Directory.Delete(trash, true);
        }
    }
}
