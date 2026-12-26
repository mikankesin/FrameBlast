using System;
using FrameBlast.Combat;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Gimmicks
{
    /// <summary>
    /// 仕掛けの、写真や攻撃が当たるところ。当たったものをそのまま知らせ、どう動くかはスイッチ（GimmickSwitch）が決める。
    /// コライダーはこのオブジェクトか、その子に付ける。向き（Z の正の側）が、撮った方向を数えるときの正面になる。
    /// </summary>
    [DisallowMultipleComponent]
    public class GimmickTarget : AimTarget, IHittable, IPhotoReceiver
    {
        [Tooltip("狙いの補助が届く角度の倍率。敵より小さくして、戦っているときに仕掛けを狙わないようにする")]
        [SerializeField, Range(0f, 2f)] float aimAssistScale = 0.6f;

        /// <summary>攻撃や写真が当たったとき</summary>
        public event Action<Hit> Struck;
        /// <summary>写真が当たったとき。Struck のあとに呼ぶ</summary>
        public event Action<Photo, Hit> PhotoReceived;

        /// <summary>もう狙わなくてよいか（動き終わった仕掛け）</summary>
        public bool IsClosed { get; set; }

        public override bool CanBeAimed => base.CanBeAimed && !IsClosed;
        public override float AimAssistScale => aimAssistScale;

        public void ReceiveHit(Hit hit)
        {
            if (enabled) Struck?.Invoke(hit);
        }

        public void ReceivePhoto(Photo photo, Hit hit)
        {
            if (enabled) PhotoReceived?.Invoke(photo, hit);
        }
    }
}
