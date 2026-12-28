using UnityEngine;

namespace FrameBlast.Combat
{
    /// <summary>1 回の攻撃の中身。弾や攻撃が、当たった相手に渡す</summary>
    public readonly struct Hit
    {
        /// <summary>ダメージ（構図のコンボの倍率を含む）</summary>
        public readonly float Damage;
        /// <summary>与える属性</summary>
        public readonly Element Element;
        /// <summary>属性の効き目（0〜1）。状態が続く時間に効く。写真の写りの良さを入れる</summary>
        public readonly float Potency;
        /// <summary>攻撃が飛んできた向き（ワールド空間、相手に向かう向き）</summary>
        public readonly Vector3 Direction;
        /// <summary>攻撃した側</summary>
        public readonly GameObject Source;
        /// <summary>Damage に含まれている、構図のコンボの倍率。反応と合わせた倍率に上限をかけるのに使う</summary>
        public readonly float ComboMultiplier;
        /// <summary>当たった場所（ワールド座標）。弾が当たったときに入る</summary>
        public readonly Vector3 Point;
        /// <summary>ボスの守りを割る攻撃か（写した岩を撃ち返したときなど）</summary>
        public readonly bool BreaksArmor;
        /// <summary>この攻撃で反応が起きたとき、反応のダメージにかける倍率</summary>
        public readonly float ReactionScale;
        /// <summary>3 色をまとめて撃った技の弾なら、その技。そうでなければ null</summary>
        public readonly ElementBlend Blend;

        public Hit(float damage, Element element, float potency, Vector3 direction, GameObject source, float comboMultiplier = 1f, Vector3 point = default, bool breaksArmor = false, float reactionScale = 1f, ElementBlend blend = null)
        {
            Damage = damage;
            Element = element;
            Potency = Mathf.Clamp01(potency);
            Direction = direction;
            Source = source;
            ComboMultiplier = Mathf.Max(1f, comboMultiplier);
            Point = point;
            BreaksArmor = breaksArmor;
            ReactionScale = reactionScale;
            Blend = blend;
        }

        /// <summary>コンボの倍率をかける前のダメージ</summary>
        public float BaseDamage => Damage / ComboMultiplier;

        /// <summary>ダメージだけを変えたもの</summary>
        public Hit WithDamage(float damage) => new Hit(damage, Element, Potency, Direction, Source, ComboMultiplier, Point, BreaksArmor, ReactionScale, Blend);

        /// <summary>向きだけを変えたもの</summary>
        public Hit WithDirection(Vector3 direction) => new Hit(Damage, Element, Potency, direction, Source, ComboMultiplier, Point, BreaksArmor, ReactionScale, Blend);

        /// <summary>当たった場所と向きを入れたもの</summary>
        public Hit At(Vector3 point, Vector3 direction) => new Hit(Damage, Element, Potency, direction, Source, ComboMultiplier, point, BreaksArmor, ReactionScale, Blend);
    }
}
