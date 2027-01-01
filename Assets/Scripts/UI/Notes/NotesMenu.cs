using System.Collections;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>遊び方メモ。構図のコンボ・写真のモード・属性の反応を、絵で見返せる（ページの切り替えは MenuPages）</summary>
    public class NotesMenu : GameMenu
    {
        void LateUpdate()
        {
            if (!IsOpen) return;
            if (CancelPressed)
            {
                Close();
                return;
            }
            KeepPlayerStopped();
        }

        /// <summary>ほかのメニューを閉じたあとに開く（ポーズから）</summary>
        public void OpenAfterClose() => StartCoroutine(OpenNextFrame());

        IEnumerator OpenNextFrame()
        {
            yield return null;
            if (CanOpen) Open();
        }
    }
}
