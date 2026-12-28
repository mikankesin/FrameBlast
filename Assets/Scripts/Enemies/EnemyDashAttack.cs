using FrameBlast.Combat;
using FrameBlast.Photography;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Enemies
{
    /// <summary>まっすぐ突進する攻撃。突進の間は向きを変えないので、横によければ通り過ぎる</summary>
    public class EnemyDashAttack : EnemyAttack
    {
        [Header("突進")]
        [Tooltip("突進する時間の範囲（始まってからの秒）")]
        [SerializeField] Vector2 dashWindow = new Vector2(0.45f, 1f);
        [Tooltip("突進の速さ（m/秒）")]
        [SerializeField, Min(0f)] float dashSpeed = 10f;

        [Header("当たり判定（突進している間だけ出る）")]
        [Tooltip("当たり判定の中心（敵から見た位置、m）")]
        [SerializeField] Vector3 hitOffset = new Vector3(0f, 0.6f, 0.5f);
        [Tooltip("当たり判定の半径（m）")]
        [SerializeField, Min(0.01f)] float hitRadius = 0.9f;

        EnemyMotor motor;
        bool hasHit;

        void Awake()
        {
            motor = GetComponent<EnemyMotor>();
        }

        /// <summary>突進している間に撮ると、「すべる」動きが写る</summary>
        public override PhotoMotion Motion => Elapsed >= dashWindow.x && Elapsed <= dashWindow.y ? PhotoMotion.Slide : PhotoMotion.None;

        protected override void OnBegin()
        {
            hasHit = false;
        }

        protected override void OnTick(PlayerHitReceiver target)
        {
            if (Elapsed < dashWindow.x || Elapsed > dashWindow.y) return;

            motor.Dash(transform.forward, dashSpeed);
            if (hasHit || !Touches(target, transform.TransformPoint(hitOffset), hitRadius)) return;
            hasHit = true;
            target.ReceiveHit(new Hit(damage, Element.None, 1f, transform.forward, gameObject));
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.2f, 0.2f, 0.8f);
            Gizmos.DrawWireSphere(transform.TransformPoint(hitOffset), hitRadius);
        }
    }
}
