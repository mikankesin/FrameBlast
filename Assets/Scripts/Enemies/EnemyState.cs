namespace FrameBlast.Enemies
{
    /// <summary>敵が今していること</summary>
    public enum EnemyState
    {
        /// <summary>縄張りの中をうろうろする</summary>
        Wander,
        /// <summary>プレイヤーに気づいた</summary>
        Notice,
        /// <summary>プレイヤーを追う</summary>
        Chase,
        /// <summary>攻撃している</summary>
        Attack,
        /// <summary>攻撃したあと、いったん離れている</summary>
        Retreat,
        /// <summary>攻撃を受けてひるんでいる</summary>
        Flinch,
        /// <summary>守っている（甲羅にこもるなど）</summary>
        Guard,
        /// <summary>転倒している</summary>
        Down,
        /// <summary>凍結・感電で動けない</summary>
        Immobilized,
        /// <summary>見失って、縄張りに戻っている</summary>
        Return,
        /// <summary>物のふりをして待ちぶせしている</summary>
        Disguise,
        /// <summary>倒れた</summary>
        Dead,
        /// <summary>使い捨てカメラで捕まった</summary>
        Captured,
    }
}
