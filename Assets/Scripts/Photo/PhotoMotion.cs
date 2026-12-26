using UnityEngine;

namespace FrameBlast.Photography
{
    /// <summary>写真に写った動き。動いているものを撮ると記録され、止まった仕掛けに撃つと、その動きが移る</summary>
    public enum PhotoMotion
    {
        /// <summary>動いていない</summary>
        [InspectorName("なし")] None,
        /// <summary>回っている（水車・歯車）</summary>
        [InspectorName("回る")] Spin,
        /// <summary>行ったり来たりしている（動く床）</summary>
        [InspectorName("行き来する")] Slide,
        /// <summary>揺れている（振り子）</summary>
        [InspectorName("揺れる")] Swing,
    }
}
