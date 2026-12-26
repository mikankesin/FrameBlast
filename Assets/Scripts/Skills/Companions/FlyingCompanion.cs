using UnityEngine;

namespace FrameBlast.Skills
{
    /// <summary>空を飛ぶ仲間（ハチ）。敵に向かって飛び、突っ込んで刺し、離れてはまた刺す。手数が多い</summary>
    public class FlyingCompanion : Companion
    {
        enum Phase { Follow, Aim, Dash, BackOff }

        [Header("ついてくる")]
        [Tooltip("プレイヤーから見た、並ぶ場所の高さ（m）")]
        [SerializeField] float followHeight = 2f;
        [Tooltip("横に並ぶ間隔（m）")]
        [SerializeField, Min(0f)] float followSpacing = 1.3f;
        [Tooltip("プレイヤーより後ろに下がる距離（m）。構えたときに、目の前をふさがないようにする")]
        [SerializeField] float followBack = 0.5f;

        [Header("飛ぶ")]
        [Tooltip("飛ぶ速さ（m/秒）")]
        [SerializeField, Min(0.1f)] float flySpeed = 10f;
        [Tooltip("加速の強さ。大きいほど、すばやく向きを変える")]
        [SerializeField, Min(0.1f)] float acceleration = 45f;
        [Tooltip("地面からの最低の高さ（m）")]
        [SerializeField, Min(0f)] float minHeight = 0.5f;

        [Header("刺す")]
        [SerializeField] Animator animator;
        [SerializeField] string stingState = "Sting";
        [SerializeField] string flyState = "Locomotion";
        [Tooltip("敵の体からこの距離まで近づいたら、刺し始める（m）")]
        [SerializeField, Min(0.1f)] float stingRange = 1.8f;
        [Tooltip("刺す前に、狙いを付ける時間（秒）")]
        [SerializeField, Min(0f)] float aimTime = 0.22f;
        [Tooltip("刺しに行くときの速さ（m/秒）")]
        [SerializeField, Min(0.1f)] float dashSpeed = 13f;
        [Tooltip("刺したあと、離れている時間（秒）")]
        [SerializeField] Vector2 backOffTime = new Vector2(0.45f, 0.8f);

        /// <summary>突っ込んでも届かないときに、あきらめるまでの時間（秒）</summary>
        const float MaxDashTime = 0.4f;
        const float TurnSpeed = 720f;

        Phase phase;
        float phaseTime;
        float phaseDuration;
        Vector3 velocity;
        Vector3 backOffPoint;
        float bobOffset;

        protected override bool CanChangeTarget => phase == Phase.Follow || phase == Phase.BackOff;

        protected override void OnJoin()
        {
            bobOffset = Index * 2.1f;
            // 使った場所から、上に散らばって飛び出す
            float angle = Count > 1 ? Mathf.Lerp(-70f, 70f, Index / (Count - 1f)) : 0f;
            velocity = Quaternion.LookRotation(Caster.forward) * Quaternion.Euler(-45f, angle, 0f) * Vector3.forward * flySpeed * 0.7f;
        }

        protected override void OnLeave()
        {
            animator.CrossFadeInFixedTime(flyState, 0.1f);
        }

        protected override void Act()
        {
            phaseTime += Time.deltaTime;
            if (Target == null && phase != Phase.Follow) Enter(Phase.Follow);

            switch (phase)
            {
                case Phase.Follow:
                    if (Target != null) Approach();
                    else Follow();
                    break;

                case Phase.Aim:
                    Steer(transform.position, 0f);
                    Look(Target.AimPoint - transform.position);
                    if (phaseTime >= phaseDuration) Enter(Phase.Dash);
                    break;

                case Phase.Dash:
                    Dash();
                    break;

                case Phase.BackOff:
                    Steer(backOffPoint, flySpeed);
                    Look(Target.AimPoint - transform.position);
                    if (phaseTime >= phaseDuration) Enter(Phase.Follow);
                    break;
            }
            KeepAboveGround();
        }

        void Enter(Phase next, float duration = 0f)
        {
            phase = next;
            phaseTime = 0f;
            phaseDuration = duration;
        }

        void Follow()
        {
            float side = (Index - (Count - 1) * 0.5f) * followSpacing;
            float bob = Mathf.Sin(Time.time * 3f + bobOffset) * 0.15f;
            Vector3 place = Caster.position + Caster.rotation * new Vector3(side, 0f, -followBack) + Vector3.up * (followHeight + bob);
            Steer(place, flySpeed);
            Look(velocity.sqrMagnitude > 4f ? velocity : Caster.forward);
        }

        void Approach()
        {
            Vector3 to = Target.AimPoint - transform.position;
            Steer(Target.AimPoint, flySpeed);
            Look(to);
            if (to.magnitude > stingRange + RadiusOf(Target)) return;
            animator.CrossFadeInFixedTime(stingState, 0.05f, 0, 0f);
            Enter(Phase.Aim, aimTime);
        }

        void Dash()
        {
            Vector3 to = Target.AimPoint - transform.position;
            Look(to);
            velocity = to.normalized * dashSpeed;
            transform.position += velocity * Time.deltaTime;

            bool reached = to.magnitude <= RadiusOf(Target) + dashSpeed * Time.deltaTime;
            if (!reached && phaseTime < MaxDashTime) return;
            if (reached)
            {
                PlayAttackSound();
                Vector3 direction = to.sqrMagnitude > 0.0001f ? to.normalized : transform.forward;
                Group.Strike(Target, transform.position, direction);
            }
            BackOff();
        }

        /// <summary>来た方へ、横にそれながら離れる。毎回ちがう向きから刺すように</summary>
        void BackOff()
        {
            if (Target == null) return;
            Vector3 away = Flat(transform.position - Target.AimPoint);
            if (away.sqrMagnitude < 0.01f) away = -Flat(transform.forward);
            away = Quaternion.Euler(0f, Random.Range(-80f, 80f), 0f) * away.normalized;
            float distance = RadiusOf(Target) + stingRange + 0.6f;
            backOffPoint = Target.AimPoint + away * distance + Vector3.up * Random.Range(0.4f, 1.2f);
            animator.CrossFadeInFixedTime(flyState, 0.15f);
            Enter(Phase.BackOff, Random.Range(backOffTime.x, backOffTime.y));
        }

        /// <summary>point へ、なめらかに向かう。近づくと遅くなる</summary>
        void Steer(Vector3 point, float speed)
        {
            Vector3 desired = Vector3.ClampMagnitude((point - transform.position) * 5f, speed);
            // プレイヤーが走っても置いていかれないように、遠いほど速くする
            float distance = Vector3.Distance(point, transform.position);
            if (distance > 6f) desired *= Mathf.Min(distance / 6f, 4f);
            velocity = Vector3.MoveTowards(velocity, desired, acceleration * Time.deltaTime);
            transform.position += velocity * Time.deltaTime;
        }

        void Look(Vector3 direction)
        {
            direction = Flat(direction);
            if (direction.sqrMagnitude < 0.0001f) return;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(direction), TurnSpeed * Time.deltaTime);
        }

        void KeepAboveGround()
        {
            if (!Cast.TryFindGround(transform.position, out float ground)) return;
            Vector3 position = transform.position;
            if (position.y >= ground + minHeight) return;
            position.y = ground + minHeight;
            transform.position = position;
        }
    }
}
