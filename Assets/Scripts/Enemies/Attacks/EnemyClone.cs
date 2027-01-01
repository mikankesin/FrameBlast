using FrameBlast.Abilities;
using FrameBlast.Audio;
using FrameBlast.Combat;
using FrameBlast.Effects;
using FrameBlast.Photography;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Enemies
{
    /// <summary>
    /// 敵の分身。相手をはさんで、本体と同じ距離に浮かび、本体に合わせて動く。攻撃するふりはするが、弾は出ない。
    /// 写真を当てるか、「見通す」モードで撮ると消える。
    /// </summary>
    [RequireComponent(typeof(PhotoSubject))]
    public class EnemyClone : AimTarget, IHittable
    {
        /// <summary>壁から離しておく距離と、相手にこれより近づかない距離（m）</summary>
        const float WallGap = 0.9f;
        const float MinDistance = 2f;

        [SerializeField] Animator animator;
        [SerializeField] string moveState = "Locomotion";
        [SerializeField] string attackState = "Attack_02";
        [Tooltip("この能力で撮ると消える")]
        [SerializeField] CameraAbilityData requiredAbility;
        [Tooltip("本体から分かれて広がるのにかかる時間（秒）")]
        [SerializeField, Min(0.01f)] float spreadTime = 0.8f;
        [Tooltip("動く速さの上限（m/秒）")]
        [SerializeField, Min(0.1f)] float speed = 14f;

        [Header("消えるとき")]
        [SerializeField] OneShotEffect popEffect;
        [SerializeField] SoundData popSound;

        PhotoSubject subject;
        EnemyBrain owner;
        float angle;
        float spread;
        float endTime;
        bool isPopped;

        protected override void Awake()
        {
            base.Awake();
            subject = GetComponent<PhotoSubject>();
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            subject.Exposed += OnExposed;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            subject.Exposed -= OnExposed;
        }

        /// <summary>body の分身になる。turn は、相手から見た、本体との角度（度）</summary>
        public void Follow(EnemyBrain body, float turn, float lifetime)
        {
            owner = body;
            angle = Mathf.DeltaAngle(0f, turn);
            endTime = Time.time + lifetime;
            animator.Play(moveState, 0, Random.value);
        }

        /// <summary>本体が攻撃を始めたので、ふりをする</summary>
        public void PretendAttack() => animator.CrossFadeInFixedTime(attackState, 0.1f, 0, 0f);

        void Update()
        {
            PlayerHitReceiver player = PlayerHitReceiver.Current;
            if (owner == null || player == null || Time.time >= endTime)
            {
                Pop();
                return;
            }
            // 本体が撮られて止まっている間は、分身も止まる
            animator.speed = owner.IsStopped ? 0f : 1f;
            if (owner.IsStopped) return;

            spread = Mathf.MoveTowards(spread, 1f, Time.deltaTime / spreadTime);
            transform.position = Vector3.MoveTowards(transform.position, PlaceAround(player.transform.position), speed * Time.deltaTime);
            Vector3 to = player.transform.position - transform.position;
            to.y = 0f;
            if (to.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(to);
        }

        /// <summary>center をはさんで、本体を angle だけ回した場所。壁があれば、その手前</summary>
        Vector3 PlaceAround(Vector3 center)
        {
            Vector3 from = owner.transform.position - center;
            from.y = 0f;
            Vector3 way = Quaternion.Euler(0f, angle * Mathf.SmoothStep(0f, 1f, spread), 0f) * from;
            float distance = way.magnitude;
            Vector3 chest = center + Vector3.up * 1.2f;
            if (distance > 0.01f && GroundProbe.TryCast(chest, way / distance, distance + WallGap, out RaycastHit wall))
                way *= Mathf.Max(MinDistance, wall.distance - WallGap) / distance;
            Vector3 place = center + way;
            // 床のない所でも浮いていられるように、地面がなければ本体の高さにする
            place.y = GroundProbe.TryFind(place + Vector3.up * 1.6f, 4f, out RaycastHit ground) ? ground.point.y : owner.transform.position.y;
            return place;
        }

        public void ReceiveHit(Hit hit)
        {
            // 本体や、ほかの敵の弾では消えない
            if (hit.Source != null && hit.Source.GetComponentInParent<CombatTarget>() != null) return;
            Pop();
        }

        void OnExposed(Photo photo)
        {
            if (photo.Carries(requiredAbility)) Pop();
        }

        /// <summary>消える</summary>
        public void Pop()
        {
            if (isPopped) return;
            isPopped = true;
            EffectPlayer.PlayAt(popEffect, AimPoint, Quaternion.identity);
            SoundPlayer.PlayAt(popSound, transform.position);
            Destroy(gameObject);
        }
    }
}
