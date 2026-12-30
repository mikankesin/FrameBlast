using FrameBlast.Audio;
using FrameBlast.Combat;
using FrameBlast.Effects;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Gimmicks
{
    /// <summary>
    /// 【8. 属性の反応で割る】属性をまとった結晶。ちがう属性を当てて、属性の反応を起こすと入る。
    /// 反応を起こす能力（ElementRules の requiredAbility）を持っていなければ、何を当てても効かない。
    /// まとっている属性は、属性の殻をまとった敵と同じ、まわりを回る結晶の色で分かる。
    /// </summary>
    [RequireComponent(typeof(GimmickTarget))]
    public class ReactionSwitch : GimmickSwitch
    {
        [Header("属性の反応")]
        [SerializeField] ElementRules rules;
        [Tooltip("まとっている属性")]
        [SerializeField] Element element = Element.Ice;
        [Tooltip("まとっている属性の目印")]
        [SerializeField] ElementAura aura;

        GimmickTarget target;

        void Awake()
        {
            target = GetComponent<GimmickTarget>();
        }

        void Start()
        {
            if (!IsOn && aura != null) aura.Show(element);
        }

        void OnEnable() => target.Struck += OnStruck;

        void OnDisable() => target.Struck -= OnStruck;

        void OnStruck(Hit hit)
        {
            if (IsOn) return;
            ElementReaction reaction = ReactionWith(hit.Element);
            if (reaction == null)
            {
                Refuse();
                return;
            }
            EffectPlayer.PlayAt(rules.BornEffect, target.AimPoint, Quaternion.identity, 1f, reaction.Color);
            foreach (SoundData sound in reaction.Sounds) SoundPlayer.PlayAt(sound, target.AimPoint);
            TurnOn();
        }

        protected override bool Accepts(Photo photo) => ReactionWith(photo.Element) != null;

        ElementReaction ReactionWith(Element other) => rules.AllowsReactions ? rules.Find(element, other) : null;

        protected override void OnSwitched()
        {
            target.IsClosed = IsOn;
            if (aura != null && IsOn) aura.Shatter();
        }
    }
}
