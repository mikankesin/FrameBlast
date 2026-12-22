namespace FrameBlast.Skills
{
    /// <summary>写真を合成しようとした結果</summary>
    public enum SynthesisResult
    {
        /// <summary>できた</summary>
        Ok,
        /// <summary>写真が 2 枚そろっていない</summary>
        NeedTwoPhotos,
        /// <summary>1 枚目の写真に、対応する技がない</summary>
        NoShape,
    }
}
