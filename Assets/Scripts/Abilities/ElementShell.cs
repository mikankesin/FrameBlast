using System;
using FrameBlast.Audio;
using FrameBlast.Combat;
using FrameBlast.Effects;
using UnityEngine;

namespace FrameBlast.Abilities
{
    /// <summary>
    /// 【属性の反応】属性の殻。まとっている間は、攻撃がほとんど通らない。
    /// 殻とちがう属性を当てて反応を起こすと割れる。同じ属性は吸われてしまう。
    /// </summary>
    [RequireComponent(typeof(CombatTarget), typeof(ElementStatus), typeof(ElementAura))]
    public class ElementShell : MonoBehaviour, IHitFilter
    {
        [SerializeField] Element element = Element.Fire;
        [Tooltip("殻がある間に受けるダメージの倍率")]
        [SerializeField, Range(0f, 1f)] float damageScale = 0.08f;
        [SerializeField] OneShotEffect blockEffect;
        [SerializeField] SoundData blockSound;
        [SerializeField] SoundData breakSound;

        CombatTarget target;
        ElementStatus status;
        ElementAura aura;

        /// <summary>殻が割れたか</summary>
        public bool IsBroken { get; private set; }

        /// <summary>まとっている（割れる前にまとっていた）属性</summary>
        public Element Element => MonsterElementField.For(element);

        /// <summary>殻が割れたとき</summary>
        public event Action Broken;

        void Awake()
        {
            target = GetComponent<CombatTarget>();
            status = GetComponent<ElementStatus>();
            aura = GetComponent<ElementAura>();
        }

        void OnEnable() => target.Reacted += OnReacted;

        void OnDisable() => target.Reacted -= OnReacted;

        void Start() => Wear(element);

        /// <summary>まとう属性を変える。割れたあとは変わらない</summary>
        public void Wear(Element next)
        {
            element = next;
            if (IsBroken) return;
            status.InnateElement = Element;
            aura.Show(Element);
        }

        void OnReacted(ElementReaction reaction)
        {
            if (IsBroken) return;
            IsBroken = true;
            status.InnateElement = MonsterElementField.For(Element.None);
            aura.Shatter();
            SoundPlayer.PlayAt(breakSound, transform.position);
            Broken?.Invoke();
        }

        public Hit Filter(Hit hit)
        {
            // 殻を割る一撃は、そのまま通す
            if (IsBroken || status.WouldReact(hit.Element)) return hit;
            Vector3 point = hit.Point != Vector3.zero ? hit.Point : target.AimPoint;
            Vector3 back = hit.Direction.sqrMagnitude > 0.01f ? -hit.Direction : transform.forward;
            EffectPlayer.PlayAt(blockEffect, point, Quaternion.LookRotation(back));
            SoundPlayer.PlayAt(blockSound, point);
            return hit.WithDamage(hit.Damage * damageScale);
        }
    }
}
