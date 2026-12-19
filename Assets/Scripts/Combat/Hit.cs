using UnityEngine;

namespace FrameBlast.Combat
{
    /// <summary>1 回の攻撃の中身。弾や攻撃が、当たった相手に渡す</summary>
    public readonly struct Hit
    {
        /// <summary>ダメージ</summary>
        public readonly float Damage;
        /// <summary>与える属性</summary>
        public readonly Element Element;
        /// <summary>属性の効き目（0〜1）。状態が続く時間に効く。写真の写りの良さを入れる</summary>
        public readonly float Potency;
        /// <summary>攻撃が飛んできた向き（ワールド空間、相手に向かう向き）</summary>
        public readonly Vector3 Direction;
        /// <summary>攻撃した側</summary>
        public readonly GameObject Source;

        public Hit(float damage, Element element, float potency, Vector3 direction, GameObject source)
        {
            Damage = damage;
            Element = element;
            Potency = Mathf.Clamp01(potency);
            Direction = direction;
            Source = source;
        }

        /// <summary>ダメージだけを変えたもの</summary>
        public Hit WithDamage(float damage) => new Hit(damage, Element, Potency, Direction, Source);
    }
}
