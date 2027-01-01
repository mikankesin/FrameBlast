using System.Collections.Generic;
using FrameBlast.Abilities;
using FrameBlast.Effects;
using UnityEngine;

namespace FrameBlast.Combat
{
    /// <summary>属性の決まり。下地の続く時間と強さ、属性どうしの反応の一覧。全部の敵で共有する</summary>
    [CreateAssetMenu(fileName = "ElementRules", menuName = "FrameBlast/属性/属性の決まり")]
    public class ElementRules : ScriptableObject
    {
        [Header("下地が続く時間（秒、効き目が最大のとき）")]
        [Tooltip("水びたし（水の下地）が続く時間（秒）")]
        [SerializeField, Min(0f)] float soakedDuration = 10f;
        [Tooltip("燃えている状態（火の下地）が続く時間（秒）")]
        [SerializeField, Min(0f)] float burningDuration = 5f;
        [Tooltip("帯電（雷の下地）が続く時間（秒）")]
        [SerializeField, Min(0f)] float chargedDuration = 8f;
        [Tooltip("冷気（氷の下地）が続く時間（秒）")]
        [SerializeField, Min(0f)] float chilledDuration = 8f;
        [Tooltip("絡みつき（草の下地）が続く時間（秒）")]
        [SerializeField, Min(0f)] float tangledDuration = 7f;
        [Tooltip("重圧（重力の下地）が続く時間（秒）")]
        [SerializeField, Min(0f)] float heavyDuration = 7f;
        [Tooltip("白飛び（光の下地）が続く時間（秒）。攻撃を始められなくなるので、短めにする")]
        [SerializeField, Min(0f)] float dazzledDuration = 4f;
        [Tooltip("影縫い（影の下地）が続く時間（秒）")]
        [SerializeField, Min(0f)] float shadowBoundDuration = 6f;
        [Tooltip("効き目が最も低いときに、続く時間を何倍にするか。反応でつく効果の時間にもかかる")]
        [SerializeField, Range(0f, 1f)] float minPotencyScale = 0.4f;

        [Header("下地の強さ")]
        [Tooltip("燃えている間、1 秒あたりに減る体力")]
        [SerializeField, Min(0f)] float burnDamagePerSecond = 4f;
        [Tooltip("帯電している間、一瞬ひるむ間隔（秒）")]
        [SerializeField, Min(0.5f)] float twitchInterval = 3f;
        [Tooltip("帯電で、一瞬ひるむ長さ（秒）")]
        [SerializeField, Min(0f)] float twitchDuration = 0.35f;
        [Tooltip("冷気のときの、動く速さの倍率")]
        [SerializeField, Range(0f, 1f)] float chilledSpeedScale = 0.7f;
        [Tooltip("絡みつきのときの、動く速さの倍率")]
        [SerializeField, Range(0f, 1f)] float tangledSpeedScale = 0.5f;
        [Tooltip("重圧のときの、動く速さの倍率")]
        [SerializeField, Range(0f, 1f)] float heavySpeedScale = 0.6f;
        [Tooltip("影縫いのときの、動く速さの倍率")]
        [SerializeField, Range(0f, 1f)] float shadowBoundSpeedScale = 0.35f;

        [Header("写真の写り")]
        [Tooltip("影縫いの相手を撮ったときの、写りの良さの倍率")]
        [SerializeField, Min(1f)] float shadowBoundPhotoScale = 1.25f;
        [Tooltip("弱点が光っている相手の頭を撮ったときの、写りの良さの倍率")]
        [SerializeField, Min(1f)] float exposedPhotoScale = 1.6f;

        [Header("焼き付き")]
        [Tooltip("焼き付いた下地が続く時間の倍率")]
        [SerializeField, Min(1f)] float etchedDurationScale = 2f;
        [Tooltip("焼き付いた下地の強さの倍率（燃える量・ひるむ回数・遅くなる量）")]
        [SerializeField, Min(1f)] float etchedStrength = 1.6f;

        [Header("ダメージの倍率")]
        [Tooltip("凍っている相手への攻撃")]
        [SerializeField, Min(1f)] float frozenDamageMultiplier = 1.5f;
        [Tooltip("防御ダウンの相手への攻撃")]
        [SerializeField, Min(1f)] float weakenedDamageMultiplier = 1.3f;
        [Tooltip("構図のコンボ・反応・凍結・防御ダウンを合わせた倍率の上限")]
        [SerializeField, Min(1f)] float maxDamageMultiplier = 5f;

        [Header("反応")]
        [Tooltip("反応を起こすのに必要なカメラの能力。空なら、いつでも起きる")]
        [SerializeField] CameraAbilityData requiredAbility;
        [SerializeField] ElementReaction[] reactions = new ElementReaction[0];
        [Tooltip("火・草・水の写真を、まとめて撃ったときの技")]
        [SerializeField] ElementReaction whiteBurst;
        [Tooltip("氷・重力・雷の写真を、まとめて撃ったときの技")]
        [SerializeField] ElementReaction blackout;
        [Tooltip("2 色が混ざり始めてから、反応が起きるまでの時間（秒）")]
        [SerializeField, Min(0f)] float mixTime = 0.18f;
        [Tooltip("混ざっていく光。2 色分を、向かい合わせに出す")]
        [SerializeField] OneShotEffect mixEffect;
        [Tooltip("混ざって生まれた色が弾ける光")]
        [SerializeField] OneShotEffect bornEffect;

        /// <summary>今、属性どうしの反応が起きるか</summary>
        public bool AllowsReactions => PlayerAbilities.Allows(requiredAbility);
        public float BurnDamagePerSecond => burnDamagePerSecond;
        public float TwitchInterval => twitchInterval;
        public float TwitchDuration => twitchDuration;
        public float ChilledSpeedScale => chilledSpeedScale;
        public float TangledSpeedScale => tangledSpeedScale;
        public float HeavySpeedScale => heavySpeedScale;
        public float ShadowBoundSpeedScale => shadowBoundSpeedScale;
        public float ShadowBoundPhotoScale => shadowBoundPhotoScale;
        public float ExposedPhotoScale => exposedPhotoScale;
        public float EtchedDurationScale => etchedDurationScale;
        public float EtchedStrength => etchedStrength;
        public float FrozenDamageMultiplier => frozenDamageMultiplier;
        public float WeakenedDamageMultiplier => weakenedDamageMultiplier;
        public float MaxDamageMultiplier => maxDamageMultiplier;
        public float MixTime => mixTime;
        public OneShotEffect MixEffect => mixEffect;
        public ElementReaction WhiteBurst => whiteBurst;
        public ElementReaction Blackout => blackout;
        public OneShotEffect BornEffect => bornEffect;

        /// <summary>効き目（0〜1）で、続く時間を何倍にするか</summary>
        public float DurationScale(float potency) => Mathf.Lerp(minPotencyScale, 1f, potency);

        /// <summary>属性だけを受けたときに付く下地。無属性なら None</summary>
        public static ElementCondition BaseOf(Element element)
        {
            switch (element)
            {
                case Element.Water: return ElementCondition.Soaked;
                case Element.Fire: return ElementCondition.Burning;
                case Element.Thunder: return ElementCondition.Charged;
                case Element.Ice: return ElementCondition.Chilled;
                case Element.Leaf: return ElementCondition.Tangled;
                case Element.Gravity: return ElementCondition.Heavy;
                case Element.Light: return ElementCondition.Dazzled;
                case Element.Shadow: return ElementCondition.ShadowBound;
                default: return ElementCondition.None;
            }
        }

        /// <summary>下地が続く時間（秒、効き目が最大のとき）</summary>
        public float BaseDuration(Element element)
        {
            switch (element)
            {
                case Element.Water: return soakedDuration;
                case Element.Fire: return burningDuration;
                case Element.Thunder: return chargedDuration;
                case Element.Ice: return chilledDuration;
                case Element.Leaf: return tangledDuration;
                case Element.Gravity: return heavyDuration;
                case Element.Light: return dazzledDuration;
                case Element.Shadow: return shadowBoundDuration;
                default: return 0f;
            }
        }

        /// <summary>2 つの属性で起きる反応。順番は関係ない。なければ null</summary>
        public ElementReaction Find(Element a, Element b)
        {
            foreach (ElementReaction reaction in reactions)
            {
                if (reaction != null && reaction.IsFor(a, b)) return reaction;
            }
            return null;
        }

        /// <summary>
        /// 3 色をまとめて撃ったときの技。光の三原色（火・草・水）か、色の三原色（氷・重力・雷）がそろっていなければ null。
        /// 両方そろっていれば、光のほうになる
        /// </summary>
        public ElementReaction FindBlend(ICollection<Element> elements)
        {
            if (!AllowsReactions) return null;
            if (elements.Contains(Element.Fire) && elements.Contains(Element.Leaf) && elements.Contains(Element.Water)) return whiteBurst;
            if (elements.Contains(Element.Ice) && elements.Contains(Element.Gravity) && elements.Contains(Element.Thunder)) return blackout;
            return null;
        }
    }
}
