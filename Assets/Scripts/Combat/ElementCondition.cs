namespace FrameBlast.Combat
{
    /// <summary>属性を受けた相手の状態</summary>
    public enum ElementCondition
    {
        /// <summary>何もない</summary>
        None,
        /// <summary>水びたし。雷で感電、氷で凍結する</summary>
        Soaked,
        /// <summary>燃えている。少しずつ体力が減る。水で消える</summary>
        Burning,
        /// <summary>凍っている。動けない。火で溶ける</summary>
        Frozen,
        /// <summary>感電している。しびれて動けない</summary>
        Shocked,
    }
}
