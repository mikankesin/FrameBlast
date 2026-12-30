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
    public class GimmickTarget : AimTarget, IHittable, IPhotoReceiver, IPhotoSpot
    {
        [Tooltip("狙いの補助が届く角度の倍率。敵より小さくして、戦っているときに仕掛けを狙わないようにする")]
        [SerializeField, Range(0f, 2f)] float aimAssistScale = 0.6f;

        /// <summary>攻撃や写真が当たったとき</summary>
        public event Action<Hit> Struck;
        /// <summary>写真が当たったとき。Struck のあとに呼ぶ</summary>
        public event Action<Photo, Hit> PhotoReceived;

        GimmickSwitch gimmick;
        bool isRejected;

        /// <summary>もう狙わなくてよいか（動き終わった仕掛け）</summary>
        public bool IsClosed { get; set; }

        public override bool CanBeAimed => base.CanBeAimed && !IsClosed;
        public override float AimAssistScale => aimAssistScale;

        AimTarget IPhotoSpot.Target => this;

        protected override void Awake()
        {
            base.Awake();
            gimmick = GetComponent<GimmickSwitch>();
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            PhotoSpots.Add(this);
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            PhotoSpots.Remove(this);
        }

        public bool Wants(Photo photo) => CanBeAimed && gimmick != null && gimmick.Wants(photo);

        public Vector3 MarkPoint(Transform viewer) => AimPoint;

        public void ReceiveHit(Hit hit)
        {
            isRejected = false;
            if (enabled) Struck?.Invoke(hit);
        }

        public void ReceivePhoto(Photo photo, Hit hit)
        {
            if (!enabled) return;
            PhotoReceived?.Invoke(photo, hit);
            if (isRejected) GiveBack(photo, hit);
        }

        /// <summary>今当たったものは合わなかったと、スイッチが伝える。写真なら、撃った人の手札に戻る</summary>
        public void Reject() => isRejected = true;

        /// <summary>撃った人の手札に、写真を戻す。手札がいっぱいなら戻さない</summary>
        static void GiveBack(Photo photo, Hit hit)
        {
            if (hit.Source == null || !hit.Source.TryGetComponent(out PhotoLauncher shooter) || shooter.Album.IsFull) return;
            photo.IsGivenBack = true;
            shooter.Album.Add(photo.Copy());
        }
    }
}
