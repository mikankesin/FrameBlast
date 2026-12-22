using System;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>ロード画面に出す、遊び方のヒント 1 つ</summary>
    [Serializable]
    public class LoadingTip
    {
        [SerializeField] string title;
        [SerializeField, TextArea] string text;
        [Tooltip("一緒に出す写真")]
        [SerializeField] Sprite photo;

        public string Title => title;
        public string Text => text;
        public Sprite Photo => photo;
    }
}
