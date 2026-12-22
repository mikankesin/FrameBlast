namespace FrameBlast.UI
{
    /// <summary>メニューの下に出す、操作の結果の文</summary>
    public static class MessageText
    {
        /// <summary>うまくいったときの文。できなかったときの赤と見分けられるように、金色にする</summary>
        public static string Success(string text) => $"<color=#F2D999>{text}</color>";
    }
}
