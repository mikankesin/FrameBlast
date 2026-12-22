namespace FrameBlast.Items
{
    /// <summary>回復アイテムを使おうとした結果</summary>
    public enum HealingResult
    {
        Ok,
        /// <summary>1 つも持っていない</summary>
        NoItem,
        /// <summary>体力が満タン</summary>
        FullHealth,
        /// <summary>使った直後か、倒れている</summary>
        NotNow,
    }
}
