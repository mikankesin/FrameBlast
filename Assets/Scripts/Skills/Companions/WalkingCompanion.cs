using FrameBlast.Enemies;
using UnityEngine;

namespace FrameBlast.Skills
{
    /// <summary>地面を走る仲間（ミミック）。敵を追いかけてかみつく。遅いが、一撃が重く、まわりの敵にも当たる</summary>
    [RequireComponent(typeof(CharacterController), typeof(EnemyMotor), typeof(EnemyAnimator))]
    public class WalkingCompanion : Companion
    {
        enum Phase { Arrive, Move, Bite }

        [Header("ついてくる")]
        [Tooltip("プレイヤーから見た、ついてくる場所（m）。後ろすぎるとカメラの前をふさぎ、前すぎると構えたときに写る")]
        [SerializeField] Vector3 followOffset = new Vector3(2f, 0f, -0.2f);
        [Tooltip("プレイヤーからこれより離れたら、そばに出直す（m）")]
        [SerializeField, Min(5f)] float warpDistance = 24f;
        [Tooltip("引っかかって進めないとき、そばに出直すまでの時間（秒）")]
        [SerializeField, Min(0.5f)] float stuckTime = 2f;

        [Header("走る")]
        [Tooltip("敵を追う速さ（m/秒）")]
        [SerializeField, Min(0.1f)] float chaseSpeed = 5.5f;
        [Tooltip("プレイヤーについていく速さ（m/秒）")]
        [SerializeField, Min(0.1f)] float followSpeed = 8f;
        [Tooltip("向きを変える速さ（度/秒）")]
        [SerializeField, Min(1f)] float turnSpeed = 420f;

        [Header("出てくる")]
        [SerializeField] string arriveState = "Reveal";
        [Tooltip("出てきてから、動き始めるまでの時間（秒）")]
        [SerializeField, Min(0f)] float arriveTime = 0.8f;

        [Header("かみつく")]
        [Tooltip("かみつく動きの状態の名前。順番に使う")]
        [SerializeField] string[] biteStates = { "Bite", "Stretch" };
        [Tooltip("敵の体からこの距離まで近づいたら、かみつく（m）")]
        [SerializeField, Min(0.1f)] float biteRange = 1.4f;
        [Tooltip("かみつき始めてから、当たるまでの時間（秒）")]
        [SerializeField, Min(0f)] float biteDelay = 0.3f;
        [Tooltip("かみつく動き全体の時間（秒）")]
        [SerializeField, Min(0.1f)] float biteDuration = 0.95f;
        [Tooltip("かみついてから、次にかみつくまでの休み（秒）")]
        [SerializeField, Min(0f)] float restTime = 0.7f;
        [Tooltip("当たる範囲の中心までの、前への距離と、半径（m）")]
        [SerializeField, Min(0f)] float hitForward = 1.3f;
        [Tooltip("かみつきが当たる広さ（半径、m）")]
        [SerializeField, Min(0.1f)] float hitRadius = 1.5f;

        CharacterController controller;
        EnemyMotor motor;
        EnemyAnimator body;
        Phase phase;
        float phaseTime;
        float nextBiteTime;
        int biteCount;
        bool hasHit;
        bool isResting;
        float blockedTime;

        protected override bool CanChangeTarget => phase != Phase.Bite;

        protected override void OnJoin()
        {
            controller = GetComponent<CharacterController>();
            motor = GetComponent<EnemyMotor>();
            body = GetComponent<EnemyAnimator>();
            // プレイヤーや敵の道と、弾やカメラをじゃましない。地面と壁には、自分が動くときにぶつかる
            controller.detectCollisions = false;
            MoveBesideCaster();
            body.Play(arriveState);
            Enter(Phase.Arrive);
        }

        protected override void OnLeave()
        {
            motor.Stop();
        }

        protected override void Act()
        {
            phaseTime += Time.deltaTime;
            switch (phase)
            {
                case Phase.Arrive:
                    if (phaseTime >= arriveTime) StartMove();
                    break;
                case Phase.Move:
                    if (Target != null) Chase();
                    else Follow();
                    break;
                case Phase.Bite:
                    Bite();
                    break;
            }
        }

        void Enter(Phase next)
        {
            phase = next;
            phaseTime = 0f;
        }

        void StartMove()
        {
            body.Play(EnemyAnimator.Locomotion);
            blockedTime = 0f;
            Enter(Phase.Move);
        }

        // ---- ついていく ----

        void Follow()
        {
            Vector3 place = Caster.TransformPoint(followOffset);
            float distance = Flat(place - transform.position).magnitude;
            // 小さな動きには付き合わない
            isResting = distance < (isResting ? 1.6f : 0.5f);
            if (isResting)
            {
                motor.Stop();
                motor.Face(transform.position + Caster.forward, turnSpeed * 0.5f);
                return;
            }
            MoveTo(place, Mathf.Clamp(distance * 2.5f, 1.5f, followSpeed), null);
        }

        void MoveTo(Vector3 point, float speed, Transform ignore)
        {
            motor.MoveTowards(point, speed, turnSpeed, ignore);
            blockedTime = motor.Speed > 0.5f && controller.velocity.magnitude < 0.3f ? blockedTime + Time.deltaTime : 0f;
            bool isFar = Vector3.Distance(transform.position, Caster.position) > warpDistance;
            if (!isFar && blockedTime < stuckTime) return;

            MoveBesideCaster();
            Appear();
            StartMove();
        }

        /// <summary>プレイヤーのそばの地面に移る</summary>
        void MoveBesideCaster()
        {
            Vector3 place = Caster.TransformPoint(followOffset);
            place.y = Cast.TryFindGround(place, out float ground) ? ground : Caster.position.y;
            controller.enabled = false;
            transform.SetPositionAndRotation(place + Vector3.up * 0.05f, Quaternion.LookRotation(Flat(Caster.forward)));
            controller.enabled = true;
            motor.Stop();
        }

        // ---- 戦う ----

        void Chase()
        {
            isResting = false;
            float distance = Flat(Target.transform.position - transform.position).magnitude;
            if (distance > biteRange + RadiusOf(Target))
            {
                MoveTo(Target.transform.position, chaseSpeed, Target.transform);
                return;
            }

            motor.Stop();
            motor.Face(Target.transform.position, turnSpeed);
            if (Time.time < nextBiteTime) return;
            hasHit = false;
            body.Play(biteStates[biteCount++ % biteStates.Length]);
            Enter(Phase.Bite);
        }

        void Bite()
        {
            motor.Stop();
            if (!hasHit)
            {
                if (Target != null) motor.Face(Target.transform.position, turnSpeed);
                if (phaseTime >= biteDelay)
                {
                    hasHit = true;
                    PlayAttackSound();
                    Group.StrikeAround(transform.position + transform.forward * hitForward + Vector3.up * 0.7f, hitRadius);
                }
            }
            if (phaseTime < biteDuration) return;
            nextBiteTime = Time.time + restTime;
            StartMove();
        }
    }
}
