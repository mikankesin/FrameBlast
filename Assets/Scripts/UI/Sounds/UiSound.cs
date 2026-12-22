namespace FrameBlast.UI
{
    /// <summary>画面を操作したときの音の種類</summary>
    public enum UiSound
    {
        None,
        /// <summary>選択を動かした</summary>
        Select,
        /// <summary>決定</summary>
        Confirm,
        /// <summary>戻る・閉じる</summary>
        Cancel,
        /// <summary>メニューを開いた</summary>
        Open,
        /// <summary>ページを切り替えた</summary>
        Page,
        /// <summary>設定の値を変えた・数を変えた</summary>
        Change,
        /// <summary>できない</summary>
        Error,
        /// <summary>ゲームを始める</summary>
        Start,
        /// <summary>装備した</summary>
        Equip,
        /// <summary>装備を外した</summary>
        Unequip,
        /// <summary>買った・売った</summary>
        Trade,
        /// <summary>作った（クラフト）</summary>
        Craft,
        /// <summary>強化した</summary>
        Upgrade,
        /// <summary>写真を合成した</summary>
        Fuse,
    }
}
