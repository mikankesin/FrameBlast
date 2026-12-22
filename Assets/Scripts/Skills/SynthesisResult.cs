namespace FrameBlast.Skills
{
    /// <summary>スキルに写真を合成しようとした結果</summary>
    public enum SynthesisResult
    {
        /// <summary>できた</summary>
        Ok,
        /// <summary>スキルを持っていない</summary>
        NeedSkill,
        /// <summary>写真を選んでいない</summary>
        NeedPhoto,
        /// <summary>同じ属性で、効き目も上がらない</summary>
        NoChange,
    }
}
