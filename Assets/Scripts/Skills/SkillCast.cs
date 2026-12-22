using System;
using FrameBlast.Combat;
using UnityEngine;

namespace FrameBlast.Skills
{
    /// <summary>スキルを 1 回使うときの中身。PlayerSkills が作り、SkillEffect に渡す</summary>
    public class SkillCast
    {
        /// <summary>威力（装備の効果を入れたもの）</summary>
        public float Damage { get; }
        public Element Element { get; }
        /// <summary>属性の効き目（0〜1）</summary>
        public float Potency { get; }
        /// <summary>使ったプレイヤー</summary>
        public Transform Caster { get; }
        /// <summary>技が出る位置</summary>
        public Transform Muzzle { get; }

        readonly Func<Vector3> aim;

        public SkillCast(float damage, Element element, float potency, Transform caster, Transform muzzle, Func<Vector3> aim)
        {
            Damage = damage;
            Element = element;
            Potency = potency;
            Caster = caster;
            Muzzle = muzzle;
            this.aim = aim;
        }

        /// <summary>今狙っている場所（ワールド座標）</summary>
        public Vector3 AimPoint => aim();

        /// <summary>direction の向きに当てる攻撃。scale は威力にかける割合</summary>
        public Hit CreateHit(Vector3 direction, float scale = 1f) => new Hit(Damage * scale, Element, Potency, direction, Caster.gameObject);
    }
}
