using UnityEngine;

namespace FrameBlast.Equipment
{
    /// <summary>装備で変わる能力。HandCapacity だけは枚数、ほかは割合（0.1 = +10%）で足す</summary>
    public enum PlayerStat
    {
        /// <summary>写真の威力（すべての写真）</summary>
        [InspectorName("写真の威力")] Attack = 0,
        /// <summary>移動の速さ（歩き・ダッシュ・構え中）</summary>
        [InspectorName("移動の速さ")] Speed = 1,
        /// <summary>水の写真の威力</summary>
        [InspectorName("水の写真の威力")] WaterAttack = 10,
        /// <summary>火の写真の威力</summary>
        [InspectorName("火の写真の威力")] FireAttack = 11,
        /// <summary>雷の写真の威力</summary>
        [InspectorName("雷の写真の威力")] ThunderAttack = 12,
        /// <summary>氷の写真の威力</summary>
        [InspectorName("氷の写真の威力")] IceAttack = 13,
        /// <summary>写りの良さ</summary>
        [InspectorName("写りの良さ")] PhotoQuality = 20,
        /// <summary>構えたときの視野の広さ。小さいほど遠くのものが大きく写る</summary>
        [InspectorName("視野の広さ")] FieldOfView = 21,
        /// <summary>次に撮れるまでの時間。小さいほど速く撮れる</summary>
        [InspectorName("次に撮れるまでの時間")] ShutterInterval = 22,
        /// <summary>構えている間の移動の速さ</summary>
        [InspectorName("構え中の速さ")] AimSpeed = 23,
        /// <summary>手札に持てる枚数（枚）</summary>
        [InspectorName("手札の枚数")] HandCapacity = 24,
        /// <summary>回避で進む距離</summary>
        [InspectorName("回避の距離")] DodgeDistance = 30,
        /// <summary>攻撃を受けた後の無敵時間</summary>
        [InspectorName("無敵時間")] InvincibleTime = 31,
    }
}
