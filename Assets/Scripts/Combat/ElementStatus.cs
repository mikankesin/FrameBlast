using System;
using UnityEngine;

namespace FrameBlast.Combat
{
    /// <summary>
    /// 属性による状態（水びたし・燃える・凍る・感電）と、属性どうしの反応。
    /// ・水 → 水びたし（燃えていたら消える）
    /// ・火 → 燃える（水びたしなら乾くだけ、凍っていたら溶ける）
    /// ・雷 → 水びたしなら感電（ダメージが大きくなり、しびれる）
    /// ・氷 → 水びたしなら凍結（動けなくなる）
    /// 状態が続く時間は、属性の効き目（写真の写りの良さ）で変わる。
    /// </summary>
    [RequireComponent(typeof(Health))]
    public class ElementStatus : MonoBehaviour
    {
        /// <summary>燃えて減った体力を、まとめて知らせる間隔（秒）</summary>
        const float BurnReportInterval = 1f;

        [Header("続く時間（秒、効き目が最大のとき）")]
        [SerializeField, Min(0f)] float soakedDuration = 10f;
        [SerializeField, Min(0f)] float burningDuration = 5f;
        [SerializeField, Min(0f)] float frozenDuration = 4f;
        [SerializeField, Min(0f)] float shockedDuration = 2f;
        [Tooltip("効き目が最も低いときに、続く時間を何倍にするか")]
        [SerializeField, Range(0f, 1f)] float minPotencyScale = 0.4f;

        [Header("反応")]
        [Tooltip("燃えている間、1 秒あたりに減る体力")]
        [SerializeField, Min(0f)] float burnDamagePerSecond = 4f;
        [Tooltip("感電させた攻撃のダメージの倍率")]
        [SerializeField, Min(1f)] float shockDamageMultiplier = 2f;
        [Tooltip("凍っている相手への攻撃のダメージの倍率")]
        [SerializeField, Min(1f)] float frozenDamageMultiplier = 1.5f;

        Health health;
        ElementCondition condition;
        float remaining;
        float burned;
        float burnTime;

        /// <summary>状態が変わったとき（前の状態、新しい状態）</summary>
        public event Action<ElementCondition, ElementCondition> ConditionChanged;
        /// <summary>燃えて体力が減ったとき。体力は毎フレーム減るが、これは 1 秒ごとにまとめた量で知らせる</summary>
        public event Action<float> Burned;

        public ElementCondition Condition => condition;
        /// <summary>前の状態が、時間がたって自然に終わったか（攻撃で変わったのなら false）</summary>
        public bool TimedOut { get; private set; }
        public float Remaining => remaining;
        /// <summary>動けない状態か（凍結・感電）。敵の動きを止めるのに使う</summary>
        public bool IsImmobilized => condition == ElementCondition.Frozen || condition == ElementCondition.Shocked;

        void Awake()
        {
            health = GetComponent<Health>();
        }

        void Update()
        {
            if (condition == ElementCondition.None) return;

            if (condition == ElementCondition.Burning) Burn();

            remaining -= Time.deltaTime;
            if (remaining > 0f) return;
            TimedOut = true;
            SetCondition(ElementCondition.None, 0f);
            TimedOut = false;
        }

        void Burn()
        {
            if (health.IsDead) return;
            float before = health.Current;
            health.TakeDamage(burnDamagePerSecond * Time.deltaTime);
            burned += before - health.Current;
            burnTime += Time.deltaTime;
            if (burnTime >= BurnReportInterval || health.IsDead) ReportBurn();
        }

        void ReportBurn()
        {
            float amount = burned;
            burned = 0f;
            burnTime = 0f;
            // 端数だけの残りは知らせない
            if (amount >= 0.5f) Burned?.Invoke(amount);
        }

        /// <summary>攻撃の属性を受けて状態を変え、反応で変わったダメージを返す</summary>
        public float Apply(in Hit hit)
        {
            float damage = hit.Damage;
            if (condition == ElementCondition.Frozen) damage *= frozenDamageMultiplier;

            float potency = Mathf.Lerp(minPotencyScale, 1f, hit.Potency);
            switch (hit.Element)
            {
                case Element.Water:
                    if (condition == ElementCondition.Burning) SetCondition(ElementCondition.None, 0f);
                    else if (condition == ElementCondition.None || condition == ElementCondition.Soaked) SetCondition(ElementCondition.Soaked, soakedDuration * potency);
                    break;

                case Element.Fire:
                    if (condition == ElementCondition.Soaked || condition == ElementCondition.Frozen) SetCondition(ElementCondition.None, 0f);
                    else SetCondition(ElementCondition.Burning, burningDuration * potency);
                    break;

                case Element.Thunder:
                    if (condition == ElementCondition.Soaked)
                    {
                        damage *= shockDamageMultiplier;
                        SetCondition(ElementCondition.Shocked, shockedDuration * potency);
                    }
                    break;

                case Element.Ice:
                    if (condition == ElementCondition.Soaked) SetCondition(ElementCondition.Frozen, frozenDuration * potency);
                    break;
            }
            return damage;
        }

        void SetCondition(ElementCondition next, float duration)
        {
            ElementCondition previous = condition;
            condition = next;
            remaining = duration;
            if (previous == ElementCondition.Burning && next != previous) ReportBurn();
            if (previous != next) ConditionChanged?.Invoke(previous, next);
        }
    }
}
