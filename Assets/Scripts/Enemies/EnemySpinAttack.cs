using FrameBlast.Audio;
using FrameBlast.Combat;
using FrameBlast.Effects;
using FrameBlast.Photography;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Enemies
{
    /// <summary>
    /// 甲羅にこもって、回りながら走り回る攻撃。相手の方へゆるく曲がり、壁や柱、相手に当たると跳ね返る。
    /// 回っている間に撮ると、写真に「回る」動きが写る。
    /// </summary>
    [RequireComponent(typeof(ModelSpin), typeof(EnemyMotor), typeof(CharacterController))]
    public class EnemySpinAttack : EnemyAttack
    {
        [Header("回転")]
        [Tooltip("走り回る時間の範囲（始まってからの秒）。それまでは、その場で回り始める")]
        [SerializeField] Vector2 runWindow = new Vector2(1f, 3.8f);
        [Tooltip("走る速さ（m/秒）")]
        [SerializeField, Min(0f)] float runSpeed = 9f;
        [Tooltip("相手の方へ曲がる速さ（度/秒）")]
        [SerializeField, Min(0f)] float steerSpeed = 35f;
        [Tooltip("見た目が回る速さ（度/秒）")]
        [SerializeField, Min(0f)] float spinSpeed = 900f;

        [Header("当たり判定")]
        [Tooltip("当たり判定の半径（m）")]
        [SerializeField, Min(0.1f)] float hitRadius = 2f;
        [Tooltip("続けて当たるまでの時間（秒）")]
        [SerializeField, Min(0.1f)] float hitInterval = 1f;

        [Header("跳ね返り")]
        [SerializeField] LayerMask wallMask = ~0;
        [SerializeField] OneShotEffect bounceEffect;
        [SerializeField] SoundData bounceSound;

        /// <summary>壁を調べる丸の大きさ（体の半径に対する倍率）。体より大きくして、扉のくぼみなどの狭い所に入り込まないようにする</summary>
        const float WallCheckScale = 1.3f;
        /// <summary>壁を調べ始める位置を、後ろに下げる距離（m）。もう触れている壁も見つけられるように</summary>
        const float WallCheckBack = 0.8f;
        /// <summary>進めているかを確かめる間隔（秒）と、進めていないとみなす割合</summary>
        const float StuckInterval = 0.3f;
        const float StuckShare = 0.3f;
        /// <summary>引っかかったときに、進めていた場所へ戻す距離（m）</summary>
        const float EscapeStep = 0.8f;
        /// <summary>相手に当たって跳ね返ってから、また相手の方へ曲がり始めるまでの時間（秒）</summary>
        const float SteerDelay = 0.8f;

        static readonly RaycastHit[] walls = new RaycastHit[8];

        ModelSpin model;
        EnemyMotor motor;
        CharacterController body;
        Vector3 heading;
        bool isRunning;
        float nextHitTime;
        Vector3 checkedPosition;
        Vector3 openPosition;
        float nextCheckTime;
        float steerTime;

        /// <summary>回り始めてから止まるまで、「回る」動きが写る</summary>
        public override PhotoMotion Motion => Elapsed > runWindow.x * 0.4f && Elapsed < runWindow.y ? PhotoMotion.Spin : PhotoMotion.None;

        void Awake()
        {
            model = GetComponent<ModelSpin>();
            motor = GetComponent<EnemyMotor>();
            body = GetComponent<CharacterController>();
        }

        protected override void OnBegin()
        {
            isRunning = false;
            nextHitTime = 0f;
            model.Spin(spinSpeed);
        }

        protected override void OnCancel() => model.Spin(0f);

        protected override void OnTick(PlayerHitReceiver target)
        {
            if (Elapsed < runWindow.x) return;
            if (Elapsed > runWindow.y)
            {
                model.Spin(0f);
                return;
            }
            if (!isRunning)
            {
                isRunning = true;
                heading = transform.forward;
                openPosition = transform.position;
                ResetCheck();
            }

            Steer(target);
            Bounce();
            EscapeIfStuck();
            motor.Dash(heading, runSpeed);

            if (!Touches(target, transform.TransformPoint(body.center), hitRadius)) return;
            Vector3 away = target.transform.position - transform.position;
            away.y = 0f;
            away = away.sqrMagnitude > 0.0001f ? away.normalized : heading;
            // 上に乗り上げないように、相手からも跳ね返る
            if (Vector3.Dot(heading, away) > 0f) heading = Vector3.Reflect(heading, away);
            if (Time.time < nextHitTime) return;
            nextHitTime = Time.time + hitInterval;
            steerTime = Time.time + SteerDelay;
            target.ReceiveHit(new Hit(damage, Element.None, 1f, away, gameObject));
        }

        void Steer(PlayerHitReceiver target)
        {
            if (target == null || Time.time < steerTime) return;
            Vector3 to = target.transform.position - transform.position;
            to.y = 0f;
            if (to.sqrMagnitude < 1f) return;
            heading = Vector3.RotateTowards(heading, to.normalized, steerSpeed * Mathf.Deg2Rad * Time.deltaTime, 0f);
        }

        void Bounce()
        {
            float radius = body.radius * transform.lossyScale.x * WallCheckScale;
            Vector3 center = transform.TransformPoint(body.center) - heading * WallCheckBack;
            // 床に触れないように、少し浮かせる
            center.y = Mathf.Max(center.y, transform.position.y + radius + 0.15f);
            int count = Physics.SphereCastNonAlloc(center, radius, heading, walls, WallCheckBack + runSpeed * 0.06f, wallMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                RaycastHit wall = walls[i];
                if (wall.distance <= 0f || wall.transform.IsChildOf(transform) || wall.collider.GetComponentInParent<IHittable>() is CombatTarget) continue;
                if (wall.collider.GetComponentInParent<PlayerHitReceiver>() != null) continue;
                Vector3 normal = new Vector3(wall.normal.x, 0f, wall.normal.z).normalized;
                if (normal == Vector3.zero || Vector3.Dot(heading, normal) >= 0f) continue;
                heading = Vector3.Reflect(heading, normal);
                EffectPlayer.PlayAt(bounceEffect, wall.point, Quaternion.LookRotation(normal));
                SoundPlayer.PlayAt(bounceSound, wall.point);
                return;
            }
        }

        /// <summary>角などに引っかかって進めないときは、向きを変えて抜け出す</summary>
        void EscapeIfStuck()
        {
            if (Time.time < nextCheckTime) return;
            Vector3 moved = transform.position - checkedPosition;
            moved.y = 0f;
            if (moved.magnitude < runSpeed * StuckInterval * StuckShare)
            {
                heading = Quaternion.Euler(0f, Random.Range(140f, 220f), 0f) * heading;
                // 壁に食い込んでいると、向きを変えても動けないので、進めていた場所の方へ少しずつ戻す
                Vector3 back = Vector3.MoveTowards(transform.position, openPosition, EscapeStep);
                body.enabled = false;
                transform.position = back;
                body.enabled = true;
            }
            else openPosition = checkedPosition;
            ResetCheck();
        }

        void ResetCheck()
        {
            checkedPosition = transform.position;
            nextCheckTime = Time.time + StuckInterval;
        }
    }
}
