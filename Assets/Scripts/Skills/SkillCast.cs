using System;
using FrameBlast.Combat;
using UnityEngine;

namespace FrameBlast.Skills
{
    /// <summary>技を 1 回使うときの中身。PlayerSkills が作り、SkillEffect に渡す</summary>
    public class SkillCast
    {
        static readonly RaycastHit[] groundHits = new RaycastHit[16];

        /// <summary>威力（装備の効果を入れたもの）</summary>
        public float Damage { get; }
        public Element Element { get; }
        /// <summary>属性の効き目（0〜1）</summary>
        public float Potency { get; }
        /// <summary>反応のダメージにかける倍率</summary>
        public float ReactionScale { get; }
        /// <summary>技の大きさと、当たる広さの倍率（図鑑がそろうと大きくなる）</summary>
        public float Reach { get; }
        /// <summary>使ったプレイヤー</summary>
        public Transform Caster { get; }
        /// <summary>技が出る位置</summary>
        public Transform Muzzle { get; }

        readonly Func<Vector3> aim;

        public SkillCast(float damage, Element element, float potency, float reactionScale, float reach, Transform caster, Transform muzzle, Func<Vector3> aim)
        {
            Damage = damage;
            Element = element;
            Potency = potency;
            ReactionScale = reactionScale;
            Reach = reach;
            Caster = caster;
            Muzzle = muzzle;
            this.aim = aim;
        }

        /// <summary>今狙っている場所（ワールド座標）</summary>
        public Vector3 AimPoint => aim();

        /// <summary>direction の向きに当てる攻撃。scale は威力にかける割合</summary>
        public Hit CreateHit(Vector3 direction, float scale = 1f) => new Hit(Damage * scale, Element, Potency, direction, Caster.gameObject, reactionScale: ReactionScale);

        /// <summary>技をさえぎる物か（地面や壁。敵・プレイヤー・弾は通す）</summary>
        public bool IsObstacle(Collider other)
        {
            return !other.transform.IsChildOf(Caster) && other.GetComponentInParent<IHittable>() == null;
        }

        /// <summary>point の真下（少し上から探す）の地面の高さ。なければ false</summary>
        public bool TryFindGround(Vector3 point, out float height) => TryFindGround(point, out height, out _);

        /// <summary>地面の高さと、面の向きを調べる</summary>
        public bool TryFindGround(Vector3 point, out float height, out Vector3 normal)
        {
            height = float.NegativeInfinity;
            normal = Vector3.up;
            int count = Physics.RaycastNonAlloc(point + Vector3.up * 2f, Vector3.down, groundHits, 6f, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                if (groundHits[i].point.y <= height || !IsObstacle(groundHits[i].collider)) continue;
                height = groundHits[i].point.y;
                normal = groundHits[i].normal;
            }
            return !float.IsNegativeInfinity(height);
        }
    }
}
