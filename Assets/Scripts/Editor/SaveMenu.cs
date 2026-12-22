using System.IO;
using FrameBlast.Saving;
using UnityEditor;
using UnityEngine;

namespace FrameBlast.EditorTools
{
    /// <summary>作っている間に使う、セーブのメニュー（上のメニューの FrameBlast）</summary>
    static class SaveMenu
    {
        [MenuItem("FrameBlast/セーブのフォルダーを開く")]
        static void OpenFolder() => EditorUtility.RevealInFinder(SaveFolder.Root);

        [MenuItem("FrameBlast/セーブを消して最初から始める")]
        static void DeleteSave()
        {
            if (!EditorUtility.DisplayDialog("セーブを消す", "コイン・持ち物・写真など、今のセーブがすべて消えます。元には戻せません。", "消す", "やめる")) return;
            SaveFolder.Delete();
            Debug.Log("[Save] セーブを消しました。次に再生すると、最初から始まります");
        }

        [MenuItem("FrameBlast/セーブのフォルダーを開く", true)]
        static bool HasSave() => Directory.Exists(SaveFolder.Root);

        // 再生中に消しても、止めたときにまた書かれてしまう
        [MenuItem("FrameBlast/セーブを消して最初から始める", true)]
        static bool CanDelete() => HasSave() && !EditorApplication.isPlayingOrWillChangePlaymode;
    }
}
