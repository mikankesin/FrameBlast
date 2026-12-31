using System;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Combat
{
    /// <summary>
    /// 属性による状態と、属性どうしの反応。決まりの中身は ElementRules と ElementReaction にある。
    /// ・属性を受けると、その色の下地が付く。同じ属性をもう一度受けると、時間が延びる
    /// ・別の属性を受けると反応して、両方の色が消える。残るのは、反応でつく効果だけ
    /// ・凍っている間は「氷」として、火と雷にだけ反応する。ほかの属性は付かない
    /// ・影は、相手の色を消さずに焼き付ける（下地が長く続き、強くなる）
    /// ・反応は、カメラの能力（ElementRules の requiredAbility）を手に入れるまで起きない。別の属性を受けると、色が置き換わる
    /// 続く時間は、属性の効き目（写真の写りの良さ）で変わる。
    /// </summary>
    [RequireComponent(typeof(Health))]
    public class ElementStatus : MonoBehaviour, IPhotoQualityBoost
    {
        /// <summary>燃えて減った体力を、まとめて知らせる間隔（秒）</summary>
        const float BurnReportInterval = 1f;
        /// <summary>状態の種類の数（ElementCondition のビットの数）</summary>
        const int ConditionCount = 14;

        [SerializeField] ElementRules rules;
        [Tooltip("凍結・感電・白飛びの時間の倍率。ボスは短くする")]
        [SerializeField, Range(0f, 1f)] float immobilizeScale = 1f;

        /// <summary>状態ごとの残り時間（ElementCondition のビットの順）</summary>
        readonly float[] remaining = new float[ConditionCount];

        Health health;
        ElementCondition conditions;
        Element baseElement;
        float burned;
        float burnTime;
        float twitchTime;

        /// <summary>状態が変わったとき（前の状態、新しい状態）</summary>
        public event Action<ElementCondition, ElementCondition> ConditionChanged;
        /// <summary>燃えて体力が減ったとき。体力は毎フレーム減るが、これは 1 秒ごとにまとめた量で知らせる</summary>
        public event Action<float> Burned;
        /// <summary>帯電していて、一瞬ひるむとき</summary>
        public event Action Twitched;

        public ElementRules Rules => rules;
        /// <summary>今の状態。重なっていることがある</summary>
        public ElementCondition Conditions => conditions;
        /// <summary>生まれつきまとっている属性（属性の殻・属性を変えるヌシ）。同じ属性は効かず、ほかの属性はいつでも反応する</summary>
        public Element InnateElement { get; set; }
        /// <summary>前の状態が、時間がたって自然に終わったか（攻撃で変わったのなら false）</summary>
        public bool TimedOut { get; private set; }
        /// <summary>動けない状態か（凍結・感電）。敵の動きを止めるのに使う</summary>
        public bool IsImmobilized => Has(ElementCondition.AnyImmobilizing);

        /// <summary>目がくらんでいて、攻撃を始められないか</summary>
        public bool IsDazzled => Has(ElementCondition.Dazzled);

        /// <summary>動く速さの倍率（足止めで 0、冷気・絡みつき・重圧・影縫いで遅い）</summary>
        public float SpeedScale
        {
            get
            {
                if (Has(ElementCondition.Snared)) return 0f;
                float scale = 1f;
                if (Has(ElementCondition.Chilled)) scale = rules.ChilledSpeedScale;
                else if (Has(ElementCondition.Tangled)) scale = rules.TangledSpeedScale;
                else if (Has(ElementCondition.Heavy)) scale = rules.HeavySpeedScale;
                else if (Has(ElementCondition.ShadowBound)) scale = rules.ShadowBoundSpeedScale;
                return Mathf.Max(0f, 1f - (1f - scale) * BaseStrength);
            }
        }

        /// <summary>下地の強さの倍率（焼き付くと強くなる）</summary>
        float BaseStrength => Has(ElementCondition.Etched) ? rules.EtchedStrength : 1f;

        /// <summary>この相手を撮ったときの、写りの良さの倍率</summary>
        public float PhotoQualityScale(BodyPart part)
        {
            float scale = Has(ElementCondition.ShadowBound) ? rules.ShadowBoundPhotoScale : 1f;
            // 部位の印がない相手は、どこを撮っても弱点とみなす
            if (Has(ElementCondition.Exposed) && (part == BodyPart.Head || part == BodyPart.None)) scale *= rules.ExposedPhotoScale;
            return scale;
        }

        /// <summary>どれか 1 つでも、その状態か</summary>
        public bool Has(ElementCondition condition) => (conditions & condition) != 0;

        void Awake()
        {
            health = GetComponent<Health>();
            InnateElement = MonsterElementField.For(Element.None);
        }

        void Update()
        {
            if (conditions == ElementCondition.None) return;

            if (Has(ElementCondition.Burning)) Burn();
            if (Has(ElementCondition.Charged)) Twitch();

            for (int i = 0; i < ConditionCount; i++) remaining[i] = Mathf.Max(0f, remaining[i] - Time.deltaTime);
            TimedOut = true;
            Refresh();
            TimedOut = false;
        }

        void Burn()
        {
            if (health.IsDead) return;
            float before = health.Current;
            health.TakeDamage(rules.BurnDamagePerSecond * BaseStrength * Time.deltaTime);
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

        void Twitch()
        {
            twitchTime += BaseStrength * Time.deltaTime;
            if (twitchTime < rules.TwitchInterval) return;
            twitchTime = 0f;
            Twitched?.Invoke();
        }

        /// <summary>攻撃の属性を受けて状態を変え、倍率をかけたダメージを返す。反応が起きたら reaction に入る</summary>
        public float Apply(in Hit hit, out ElementReaction reaction)
        {
            reaction = hit.Blend != null ? hit.Blend.Take() : FindReaction(hit.Element);
            // この攻撃でつく効果は、この攻撃のダメージには影響しない
            float damage = Amplify(hit, reaction != null ? reaction.DamageMultiplier * hit.ReactionScale : 1f);

            float scale = rules.DurationScale(hit.Potency);
            if (reaction != null) React(reaction, scale);
            else if (hit.Blend == null) AddBase(hit.Element, scale);
            Refresh();
            return damage;
        }

        /// <summary>今の状態と反応の倍率をかけたダメージ。構図のコンボと合わせて、上限を超えないようにする</summary>
        public float Amplify(in Hit hit, float reactionMultiplier = 1f)
        {
            float multiplier = hit.ComboMultiplier * reactionMultiplier;
            if (Has(ElementCondition.Frozen)) multiplier *= rules.FrozenDamageMultiplier;
            if (Has(ElementCondition.Weakened)) multiplier *= rules.WeakenedDamageMultiplier;
            return hit.BaseDamage * Mathf.Min(multiplier, rules.MaxDamageMultiplier);
        }

        /// <summary>反応でまわりに広がった色を付ける。もう色が付いていたら付けない（反応が止まらなくなるのを防ぐ）</summary>
        public void Stain(Element element, float potency)
        {
            if (health.IsDead || baseElement != Element.None) return;
            AddBase(element, rules.DurationScale(potency));
            Refresh();
        }

        /// <summary>element の下地を付ける。生まれつきの属性と同じなら付かない。凍っている間も付かない</summary>
        void AddBase(Element element, float scale)
        {
            if (element == Element.None || element == InnateElement || Has(ElementCondition.Frozen)) return;
            SetBase(element, BaseTime(element, scale));
        }

        /// <summary>効果を付ける。もう付いていれば、長いほうの時間にする</summary>
        public void Grant(ElementCondition condition, float duration)
        {
            Extend(condition, duration);
            Refresh();
        }

        /// <summary>今 element を受けたら、反応が起きるか</summary>
        public bool WouldReact(Element element) => FindReaction(element) != null;

        ElementReaction FindReaction(Element element)
        {
            if (element == Element.None || !rules.AllowsReactions) return null;
            bool frozen = Has(ElementCondition.Frozen);
            // ほかの色を当て続けて、凍らせたまま何度も反応させるのを防ぐ
            if (frozen && element != Element.Fire && element != Element.Thunder) return null;
            Element current = frozen ? Element.Ice : baseElement != Element.None ? baseElement : InnateElement;
            if (current == Element.None || current == element) return null;
            return rules.Find(current, element);
        }

        void React(ElementReaction reaction, float scale)
        {
            if (reaction.EtchesBase) Etch(reaction.PartnerOf(Element.Shadow), scale);
            else SetBase(Element.None, 0f);
            Clear(ElementCondition.Frozen);
            foreach (ConditionGrant grant in reaction.Grants)
            {
                bool immobilizes = (grant.condition & ElementCondition.AnyImmobilizing) != 0;
                Extend(grant.condition, grant.duration * scale * (immobilizes ? immobilizeScale : 1f));
            }
        }

        /// <summary>element の下地を焼き付ける。生まれつきの属性なら、下地にはしない</summary>
        void Etch(Element element, float scale)
        {
            if (element == InnateElement)
            {
                SetBase(Element.None, 0f);
                return;
            }
            float duration = BaseTime(element, scale) * rules.EtchedDurationScale;
            SetBase(element, duration);
            Extend(ElementCondition.Etched, duration);
        }

        /// <summary>element の下地が続く時間（秒）。攻撃を止める白飛びは、ボスには短くする</summary>
        float BaseTime(Element element, float scale) => rules.BaseDuration(element) * scale * (element == Element.Light ? immobilizeScale : 1f);

        void SetBase(Element element, float duration)
        {
            if (element != baseElement)
            {
                Clear(ElementCondition.AnyBase | ElementCondition.Etched);
                baseElement = element;
                twitchTime = 0f;
            }
            Extend(ElementRules.BaseOf(element), duration);
        }

        void Extend(ElementCondition condition, float duration)
        {
            for (int i = 0; i < ConditionCount; i++)
            {
                if (((int)condition & 1 << i) != 0) remaining[i] = Mathf.Max(remaining[i], duration);
            }
        }

        void Clear(ElementCondition condition)
        {
            for (int i = 0; i < ConditionCount; i++)
            {
                if (((int)condition & 1 << i) != 0) remaining[i] = 0f;
            }
        }

        /// <summary>残り時間から今の状態を決め直して、変わっていれば知らせる</summary>
        void Refresh()
        {
            ElementCondition next = ElementCondition.None;
            for (int i = 0; i < ConditionCount; i++)
            {
                if (remaining[i] > 0f) next |= (ElementCondition)(1 << i);
            }
            if (next == conditions) return;

            ElementCondition previous = conditions;
            conditions = next;
            if ((next & ElementCondition.AnyBase) == 0) baseElement = Element.None;
            if ((previous & ~next & ElementCondition.Burning) != 0) ReportBurn();
            ConditionChanged?.Invoke(previous, next);
        }
    }
}
