using FrameBlast.Audio;
using FrameBlast.Combat;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Enemies
{
    /// <summary>
    /// 扇形なぎ払い。前を大きく横になぐ。離れるか、逆に懐へもぐり込めばよけられる。
    /// 向きを追うのをやめたところで、当たる広さの予告が出る。
    /// </summary>
    public class EnemyArcSweepAttack : EnemyGroundAttack
    {
        [Header("なぎ払い")]
        [Tooltip("当たる時間（始まってからの秒）")]
        [SerializeField, Min(0.1f)] float strikeTime = 0.6f;
        [Tooltip("当たる広さ（度）。前を中心に、左右を合わせたもの。360 なら、まわり全部")]
        [SerializeField, Range(20f, 360f)] float angle = 180f;
        [Tooltip("当たる距離の範囲（m）。近い方より内側は当たらない")]
        [SerializeField] Vector2 reach = new Vector2(1.5f, 5f);
        [Tooltip("なぎ払った跡に出すエフェクトの数")]
        [SerializeField, Min(0)] int burstCount = 5;
        [SerializeField] SoundData strikeSound;

        bool hasWarned;
        bool hasStruck;

        protected override void OnBegin()
        {
            base.OnBegin();
            hasWarned = false;
            hasStruck = false;
        }

        protected override void OnTick(PlayerHitReceiver target)
        {
            if (!hasWarned && Elapsed >= Mathf.Min(TrackTime, strikeTime * 0.7f))
            {
                hasWarned = true;
                AddMarker().ShowSector(transform.position, transform.rotation, reach.x, reach.y, angle, WarningColor, strikeTime - Elapsed, 0.06f);
            }
            if (hasStruck || Elapsed < strikeTime) return;
            hasStruck = true;
            Strike(target);
        }

        void Strike(PlayerHitReceiver target)
        {
            SoundPlayer.PlayAt(strikeSound, transform.position);
            float middle = Mathf.Lerp(reach.x, reach.y, 0.7f);
            for (int i = 0; i < burstCount; i++)
            {
                float share = angle >= 360f ? i / (float)burstCount : burstCount == 1 ? 0.5f : (i + 0.5f) / burstCount;
                Vector3 direction = Quaternion.Euler(0f, (share - 0.5f) * angle, 0f) * transform.forward;
                Burst(OnGround(transform.position + direction * middle) + Vector3.up * 0.4f);
            }

            if (target == null || !IsStandingIn(target, transform.position, reach.y)) return;
            Vector3 to = Flat(target.transform.position - transform.position);
            if (to.magnitude < reach.x || Vector3.Angle(transform.forward, to) > angle * 0.5f) return;
            target.ReceiveHit(CreateHit(to.normalized));
        }
    }
}
