using System;
using UnityEngine;

namespace FrameBlast.Decorations
{
    /// <summary>デコに使う絵 1 つ（スタンプ・フレーム・柄）。id はセーブに残り、画像のファイル名と同じになる</summary>
    [Serializable]
    public class DecoPicture
    {
        [SerializeField] string id;
        [SerializeField] Texture2D texture;

        public string Id => id;
        public Texture2D Texture => texture;
    }
}
