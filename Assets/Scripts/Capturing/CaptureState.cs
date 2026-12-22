namespace FrameBlast.Capturing
{
    /// <summary>使い捨てカメラで狙っている相手を、今捕まえられるか</summary>
    public enum CaptureState
    {
        /// <summary>モンスターが写っていない</summary>
        NoTarget,
        /// <summary>スキルにならないモンスター</summary>
        CannotCapture,
        /// <summary>まだ元気で、捕まえられない</summary>
        TooHealthy,
        /// <summary>今なら捕まえられる</summary>
        Ready,
    }
}
