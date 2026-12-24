using System;
using System.Collections.Generic;
using UnityEngine;

namespace FrameBlast.Combat
{
    /// <summary>
    /// 攻撃が当たる相手。当たった攻撃を、属性の反応（ElementStatus）を通してから体力（Health）に渡す。
    /// コライダーはこのオブジェクトか、その子に付ける。
    /// </summary>
    [RequireComponent(typeof(Health))]
    public class CombatTarget : MonoBehaviour, IHittable
    {
        static readonly List<CombatTarget> active = new List<CombatTarget>();

        /// <summary>今シーンにいる、攻撃が当たる相手の一覧（狙いの補助に使う）</summary>
        public static IReadOnlyList<CombatTarget> Active => active;

        /// <summary>どれかの相手がダメージを受けたとき（画面に数字を出すのに使う）</summary>
        public static event Action<DamageReport> DamageTaken;

        [Tooltip("狙う中心。空なら、子の Renderer をまとめた範囲の中心")]
        [SerializeField] Transform aimPoint;

        [Header("開発用")]
        [Tooltip("当たった攻撃の中身をコンソールに出す")]
        [SerializeField] bool logHits = true;

        Health health;
        ElementStatus status;
        IHitFilter filter;
        Renderer[] renderers;

        /// <summary>攻撃が当たったとき（反応で変わったあとのダメージ）</summary>
        public event Action<Hit> HitReceived;
        /// <summary>コンボを受けたとき（転倒などの動きは、敵の側でこれを受けて行う）</summary>
        public event Action<IReadOnlyList<ComboKind>> ComboReceived;

        public Health Health => health;
        public ElementStatus Status => status;

        void Awake()
        {
            health = GetComponent<Health>();
            status = GetComponent<ElementStatus>();
            filter = GetComponent<IHitFilter>();
            renderers = GetComponentsInChildren<Renderer>();
        }

        void OnEnable()
        {
            if (!active.Contains(this)) active.Add(this);
            if (status != null) status.Burned += OnBurned;
        }

        void OnDisable()
        {
            active.Remove(this);
            if (status != null) status.Burned -= OnBurned;
        }

        /// <summary>狙う中心（ワールド座標）</summary>
        public Vector3 AimPoint
        {
            get
            {
                if (aimPoint != null) return aimPoint.position;
                Bounds bounds = GetBounds();
                return bounds.size == Vector3.zero ? transform.position : bounds.center;
            }
        }

        /// <summary>見た目の範囲（ワールド空間）</summary>
        public Bounds GetBounds()
        {
            Bounds bounds = new Bounds(transform.position, Vector3.zero);
            bool found = false;
            foreach (Renderer r in renderers)
            {
                if (r == null || !r.enabled) continue;
                if (found) bounds.Encapsulate(r.bounds);
                else { bounds = r.bounds; found = true; }
            }
            return bounds;
        }

        public void ReceiveHit(Hit hit)
        {
            if (health.IsDead || !enabled) return;

            float original = hit.Damage;
            if (filter != null) hit = filter.Filter(hit);
            float damage = status != null ? status.Apply(hit) : hit.Damage;
            Hit applied = hit.WithDamage(damage);
            health.TakeDamage(damage);
            HitReceived?.Invoke(applied);
            DamageTaken?.Invoke(new DamageReport(this, damage, hit.Element, original > 0f ? damage / original : 1f, false));

            if (logHits)
            {
                string state = status != null ? status.Condition.ToString() : "-";
                Debug.Log($"[Hit] {name} に {damage:0.#} ダメージ（属性 {hit.Element}）→ 体力 {health.Current:0}/{health.Max:0}・状態 {state}");
            }
        }

        void OnBurned(float amount) => DamageTaken?.Invoke(new DamageReport(this, amount, Element.Fire, 1f, true));

        /// <summary>コンボを受ける。ダメージは、それぞれの攻撃に倍率をかけて ReceiveHit で受ける</summary>
        public void ReceiveCombo(IReadOnlyList<ComboKind> combos)
        {
            if (health.IsDead || combos.Count == 0) return;
            ComboReceived?.Invoke(combos);
            if (logHits) Debug.Log($"[Combo] {name} に {string.Join("・", combos)}");
        }
    }
}
