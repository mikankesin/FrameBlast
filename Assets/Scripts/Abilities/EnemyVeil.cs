using FrameBlast.Audio;
using FrameBlast.Combat;
using FrameBlast.Effects;
using FrameBlast.Enemies;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Abilities
{
    /// <summary>
    /// 【見通しのレンズ】ふだんは姿の見えない敵。「見通す」モードで構えると、うっすら見える（GhostView）。
    /// その写真に写ると「現像」されて、ひるんで姿を現す。しばらくすると、また消える。
    /// 見えない間は、攻撃がほとんど効かない。攻撃を始めるときだけ、一瞬気配が見える。
    /// </summary>
    [RequireComponent(typeof(EnemyBrain), typeof(CombatTarget), typeof(PhotoSubject))]
    [RequireComponent(typeof(GhostView))]
    public class EnemyVeil : MonoBehaviour, IHitFilter
    {
        [Tooltip("本当の体。消えている間は隠す")]
        [SerializeField] Renderer[] bodies = new Renderer[0];
        [Tooltip("撮られてから、姿が見えている時間（秒）。写りの悪い写真のときと、良い写真のとき")]
        [SerializeField] Vector2 revealedTime = new Vector2(5f, 9f);
        [Tooltip("撮られたときに、ひるむ時間（秒）")]
        [SerializeField, Min(0f)] float staggerTime = 1.4f;
        [Tooltip("見えない間に受けるダメージの倍率")]
        [SerializeField, Range(0f, 1f)] float hiddenDamageScale = 0.1f;

        [Header("知らせ")]
        [Tooltip("攻撃を始めるときに、気配が見える時間（秒）")]
        [SerializeField, Min(0.01f)] float omenTime = 0.8f;
        [SerializeField, Range(0f, 1f)] float omenLevel = 0.6f;
        [Tooltip("また消える前に、点滅する時間（秒）")]
        [SerializeField, Min(0f)] float warningTime = 1.5f;

        [Header("演出")]
        [SerializeField] OneShotEffect changeEffect;
        [SerializeField] SoundData revealSound;
        [SerializeField] SoundData vanishSound;

        EnemyBrain brain;
        CombatTarget target;
        PhotoSubject subject;
        GhostView ghost;
        float hideTime;
        float omenEnd;

        /// <summary>姿を消しているか</summary>
        public bool IsHidden { get; private set; }

        void Awake()
        {
            brain = GetComponent<EnemyBrain>();
            target = GetComponent<CombatTarget>();
            subject = GetComponent<PhotoSubject>();
            ghost = GetComponent<GhostView>();
            SetHidden(true);
        }

        void OnEnable()
        {
            subject.Exposed += OnExposed;
            brain.StateChanged += OnStateChanged;
            if (target.Status != null) target.Status.ConditionChanged += OnConditionChanged;
        }

        void OnDisable()
        {
            subject.Exposed -= OnExposed;
            brain.StateChanged -= OnStateChanged;
            if (target.Status != null) target.Status.ConditionChanged -= OnConditionChanged;
        }

        void Update()
        {
            if (IsHidden)
            {
                ghost.Hint = omenLevel * Mathf.Clamp01((omenEnd - Time.time) / omenTime);
                return;
            }
            float left = hideTime - Time.time;
            ghost.Hint = left > 0f && left < warningTime && CanHide() ? Mathf.PingPong(left * 5f, 1f) : 0f;
            if (left <= 0f && CanHide())
            {
                SetHidden(true);
                Announce(vanishSound);
            }
        }

        /// <summary>攻撃の途中や、動けない間は消えない</summary>
        bool CanHide()
        {
            if (brain.IsStopped) return false;
            switch (brain.State)
            {
                case EnemyState.Wander:
                case EnemyState.Chase:
                case EnemyState.Retreat:
                case EnemyState.Return:
                    return true;
                default:
                    return false;
            }
        }

        void OnExposed(Photo photo)
        {
            if (!ghost.Develops(photo)) return;
            bool wasHidden = IsHidden;
            Reveal(photo.AbilityTime(revealedTime));
            if (wasHidden) brain.Stagger(staggerTime);
        }

        void OnStateChanged(EnemyState state)
        {
            switch (state)
            {
                case EnemyState.Attack:
                    omenEnd = Time.time + omenTime;
                    break;
                // 凍ったり倒れたりしたら、隠れていられない
                case EnemyState.Down:
                case EnemyState.Immobilized:
                case EnemyState.Dead:
                    Reveal(revealedTime.x);
                    break;
            }
        }

        /// <summary>光を浴びたら、姿が出る</summary>
        void OnConditionChanged(ElementCondition previous, ElementCondition next)
        {
            if ((next & ~previous & ElementCondition.Dazzled) != 0) Reveal(revealedTime.x);
        }

        void Reveal(float time)
        {
            hideTime = Mathf.Max(hideTime, Time.time + time);
            if (!IsHidden) return;
            SetHidden(false);
            Announce(revealSound);
        }

        void SetHidden(bool hidden)
        {
            IsHidden = hidden;
            target.IsConcealed = hidden;
            ghost.IsHidden = hidden;
            ghost.Hint = 0f;
            foreach (Renderer body in bodies) if (body != null) body.enabled = !hidden;
        }

        void Announce(SoundData sound)
        {
            EffectPlayer.PlayAt(changeEffect, brain.BodyBounds.center, Quaternion.identity);
            SoundPlayer.PlayAt(sound, transform.position);
        }

        public Hit Filter(Hit hit) => IsHidden ? hit.WithDamage(hit.Damage * hiddenDamageScale) : hit;
    }
}
