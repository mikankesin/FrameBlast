using FrameBlast.Abilities;
using FrameBlast.Combat;
using FrameBlast.Effects;
using FrameBlast.Enemies;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Bosses
{
    /// <summary>
    /// 【時止まりの大水車ガメ】甲羅に弱点はない。「移す」モードで動きを写した写真を当てると、動きが移って構えが崩れる。
    /// 回って走り回っているところへ「回る」写真を当てると、回りすぎて一度で崩れ、長く倒れる。
    /// </summary>
    [RequireComponent(typeof(ModelSpin))]
    public class ShellArmor : BossArmor
    {
        [Header("動きを移す")]
        [SerializeField] CameraAbilityData requiredAbility;
        [Tooltip("「回る」写真を当てたときに、構えが減る割合")]
        [SerializeField, Range(0f, 1f)] float spinShare = 0.6f;
        [Tooltip("「すべる」写真を当てたときに、構えが減る割合")]
        [SerializeField, Range(0f, 1f)] float slideShare = 0.4f;
        [Tooltip("回っているところを崩されたときの、倒れている時間（秒）")]
        [SerializeField, Min(0.1f)] float overspinTime = 8f;
        [Tooltip("続けて移せるまでの時間（秒）。まとめて撃っても 1 枚分だけ効く")]
        [SerializeField, Min(0f)] float interval = 1.2f;
        [Tooltip("動きが移ったときに回る速さ（度/秒）")]
        [SerializeField, Min(0f)] float flingSpeed = 1500f;
        [SerializeField] OneShotEffect transferEffect;

        ModelSpin model;
        float readyTime;

        protected override bool IsWeakTo(in Hit hit) => false;

        protected override void Awake()
        {
            base.Awake();
            model = GetComponent<ModelSpin>();
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            Target.PhotoReceived += OnPhotoReceived;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            Target.PhotoReceived -= OnPhotoReceived;
        }

        void OnPhotoReceived(Photo photo, Hit hit)
        {
            if (photo.Motion == PhotoMotion.None || IsDown || Time.time < readyTime || !photo.Carries(requiredAbility)) return;
            readyTime = Time.time + interval;
            EffectPlayer.PlayAt(transferEffect, Brain.BodyBounds.center, Quaternion.identity);

            bool isSpinning = Brain.CurrentMotion == PhotoMotion.Spin;
            if (isSpinning && photo.Motion == PhotoMotion.Spin) Break(overspinTime);
            else HitPosture(photo.Motion == PhotoMotion.Spin ? spinShare : slideShare);
            // 走り回っている間は、崩れなければそのまま回り続ける
            if (IsDown || !isSpinning) model.Fling(flingSpeed);
        }
    }
}
