namespace FrameBlast.Combat
{
    /// <summary>まとめて撃ったモンスターの写真の構図でできる技</summary>
    public enum ComboKind
    {
        /// <summary>プレス：左右（または前後）からはさむ</summary>
        Press,
        /// <summary>転倒：脚と頭をねらう</summary>
        Topple,
        /// <summary>集中砲火：同じ角度から 3 枚以上</summary>
        FocusFire,
    }
}
