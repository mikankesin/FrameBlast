using System;
using System.Collections.Generic;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Combat
{
    /// <summary>
    /// 攻撃が当たる相手。当たった攻撃を、属性の反応（ElementStatus）を通してから体力（Health）に渡す。
    /// 反応が起きたら、爆発や連鎖など、まわりに広がる分を ReactionSequence に任せる。
    /// コライダーはこのオブジェクトか、その子に付ける。
    /// </summary>
    [RequireComponent(typeof(Health))]
    public class CombatTarget : AimTarget, IHittable, IPhotoReceiver
    {
        static readonly List<CombatTarget> active = new List<CombatTarget>();

        /// <summary>今シーンにいる、攻撃が当たる相手の一覧（狙いの補助に使う）</summary>
        public static IReadOnlyList<CombatTarget> Active => active;

        /// <summary>どれかの相手がダメージを受けたとき（画面に数字を出すのに使う）</summary>
        public static event Action<DamageReport> DamageTaken;
        /// <summary>どれかの相手に、構図のコンボが決まったとき</summary>
        public static event Action<IReadOnlyList<ComboKind>> ComboLanded;

        [Tooltip("頭の上に体力バーを出さないか（ボスは、画面の上に大きく出す）")]
        [SerializeField] bool hidesHeadBar;

        [Header("開発用")]
        [Tooltip("当たった攻撃の中身をコンソールに出す")]
        [SerializeField] bool logHits = true;

        Health health;
        ElementStatus status;
        IHitFilter filter;

        /// <summary>攻撃が当たったとき（反応で変わったあとのダメージ）</summary>
        public event Action<Hit> HitReceived;
        /// <summary>コンボを受けたとき（転倒などの動きは、敵の側でこれを受けて行う）</summary>
        public event Action<IReadOnlyList<ComboKind>> ComboReceived;
        /// <summary>属性の反応が起きたとき。HitReceived より先に知らせる</summary>
        public event Action<ElementReaction> Reacted;
        /// <summary>動かされたとき（動かす向きと距離、m）</summary>
        public event Action<Vector3> Shoved;

        /// <summary>写真が当たったとき。HitReceived のあとに知らせる</summary>
        public event Action<Photo, Hit> PhotoReceived;

        public Health Health => health;
        public ElementStatus Status => status;
        public bool HidesHeadBar => hidesHeadBar;

        /// <summary>姿が見えないか。その間は、狙いの補助が効かず、体力バーも出ず、仲間も気づかない</summary>
        public bool IsConcealed { get; set; }

        public override bool CanBeAimed => base.CanBeAimed && !health.IsDead && !IsConcealed;

        protected override void Awake()
        {
            base.Awake();
            health = GetComponent<Health>();
            status = GetComponent<ElementStatus>();
            filter = GetComponent<IHitFilter>();
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            if (!active.Contains(this)) active.Add(this);
            if (status != null) status.Burned += OnBurned;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            active.Remove(this);
            if (status != null) status.Burned -= OnBurned;
        }

        public void ReceiveHit(Hit hit) => Receive(hit, null);

        /// <summary>反応の爆発や連鎖を受ける。下地は付かず、続けて反応もしない</summary>
        public void ReceiveReactionHit(Hit hit, ElementReaction cause) => Receive(hit, cause);

        void Receive(Hit hit, ElementReaction cause)
        {
            if (health.IsDead || !enabled) return;

            float original = hit.Damage;
            if (filter != null) hit = filter.Filter(hit);
            ElementReaction reaction = null;
            float damage = hit.Damage;
            if (status != null) damage = cause == null ? status.Apply(hit, out reaction) : status.Amplify(hit);
            Hit applied = hit.WithDamage(damage);
            health.TakeDamage(damage);
            if (reaction != null) Reacted?.Invoke(reaction);
            HitReceived?.Invoke(applied);
            DamageTaken?.Invoke(new DamageReport(this, damage, hit.Element, original > 0f ? damage / original : 1f, false, reaction != null ? reaction : cause));
            if (reaction != null) ReactionSequence.Play(reaction, status.Rules, this, hit);

            if (logHits)
            {
                string state = status != null ? status.Conditions.ToString() : "-";
                Debug.Log($"[Hit] {name} に {damage:0.#} ダメージ（属性 {hit.Element}）→ 体力 {health.Current:0}/{health.Max:0}・状態 {state}{(reaction != null ? $"・反応 {reaction.DisplayName}" : "")}");
            }
        }

        void OnBurned(float amount) => DamageTaken?.Invoke(new DamageReport(this, amount, Element.Fire, 1f, true));

        public void ReceivePhoto(Photo photo, Hit hit)
        {
            if (enabled && !health.IsDead) PhotoReceived?.Invoke(photo, hit);
        }

        /// <summary>offset の分だけ動かす（吹き飛ばし・吸い込み）</summary>
        public void Shove(Vector3 offset) => Shoved?.Invoke(offset);

        /// <summary>コンボを受ける。ダメージは、それぞれの攻撃に倍率をかけて ReceiveHit で受ける</summary>
        public void ReceiveCombo(IReadOnlyList<ComboKind> combos)
        {
            if (health.IsDead || combos.Count == 0) return;
            ComboReceived?.Invoke(combos);
            ComboLanded?.Invoke(combos);
            if (logHits) Debug.Log($"[Combo] {name} に {string.Join("・", combos)}");
        }
    }
}
