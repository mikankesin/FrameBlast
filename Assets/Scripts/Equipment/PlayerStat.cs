namespace FrameBlast.Equipment
{
    /// <summary>装備で変わる能力。HandCapacity だけは枚数、ほかは割合（0.1 = +10%）で足す</summary>
    public enum PlayerStat
    {
        /// <summary>写真の威力（すべての写真）</summary>
        Attack = 0,
        /// <summary>移動の速さ（歩き・ダッシュ・構え中）</summary>
        Speed = 1,
        /// <summary>水の写真の威力</summary>
        WaterAttack = 10,
        /// <summary>火の写真の威力</summary>
        FireAttack = 11,
        /// <summary>雷の写真の威力</summary>
        ThunderAttack = 12,
        /// <summary>氷の写真の威力</summary>
        IceAttack = 13,
        /// <summary>写りの良さ</summary>
        PhotoQuality = 20,
        /// <summary>構えたときの視野の広さ。小さいほど遠くのものが大きく写る</summary>
        FieldOfView = 21,
        /// <summary>次に撮れるまでの時間。小さいほど速く撮れる</summary>
        ShutterInterval = 22,
        /// <summary>構えている間の移動の速さ</summary>
        AimSpeed = 23,
        /// <summary>手札に持てる枚数（枚）</summary>
        HandCapacity = 24,
        /// <summary>回避で進む距離</summary>
        DodgeDistance = 30,
        /// <summary>攻撃を受けた後の無敵時間</summary>
        InvincibleTime = 31,
    }
}
