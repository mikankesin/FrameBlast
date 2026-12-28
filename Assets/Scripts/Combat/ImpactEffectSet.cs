using FrameBlast.Effects;
using UnityEngine;

namespace FrameBlast.Combat
{
    /// <summary>弾が当たった瞬間のエフェクトのセット。属性ごとと、地面や壁に当たったときで決める</summary>
    [CreateAssetMenu(fileName = "ImpactEffectSet", menuName = "FrameBlast/エフェクト/当たった瞬間のセット")]
    public class ImpactEffectSet : ScriptableObject
    {
        /// <summary>相手の体に埋もれないように、手前にずらす距離（m）</summary>
        const float HitOffset = 0.3f;

        [Header("相手に当たった")]
        [SerializeField] OneShotEffect none;
        [SerializeField] OneShotEffect water;
        [SerializeField] OneShotEffect fire;
        [SerializeField] OneShotEffect thunder;
        [SerializeField] OneShotEffect ice;
        [SerializeField] OneShotEffect leaf;
        [SerializeField] OneShotEffect gravity;
        [SerializeField] OneShotEffect light;
        [SerializeField] OneShotEffect shadow;

        [Header("地面や壁に当たった")]
        [Tooltip("飛び散る石や土ぼこり。面から外に向けて出す")]
        [SerializeField] OneShotEffect wall;
        [Tooltip("一緒に出す、属性のエフェクトの大きさの倍率（0 で出さない）")]
        [SerializeField, Min(0f)] float wallElementScale = 0.6f;

        /// <summary>相手に当たったときに出す。direction は弾が飛んできた向き</summary>
        public void PlayHit(Element element, Vector3 point, Vector3 direction, float scale)
        {
            Quaternion rotation = direction.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(-direction) : Quaternion.identity;
            EffectPlayer.PlayAt(ForHit(element), point - direction * HitOffset, rotation, scale);
        }

        /// <summary>爆発などで、上に向けて大きく出す</summary>
        public void PlayBurst(Element element, Vector3 point, float scale)
        {
            EffectPlayer.PlayAt(ForHit(element), point, Quaternion.LookRotation(Vector3.up), scale);
        }

        /// <summary>地面や壁に当たったときに出す。normal は面の向き</summary>
        public void PlayWall(Element element, Vector3 point, Vector3 normal, float scale)
        {
            Quaternion outward = Quaternion.LookRotation(normal);
            EffectPlayer.PlayAt(wall, point, outward, scale);
            EffectPlayer.PlayAt(ForHit(element), point + normal * 0.1f, outward, scale * wallElementScale);
        }

        OneShotEffect ForHit(Element element)
        {
            switch (element)
            {
                case Element.Water: return water;
                case Element.Fire: return fire;
                case Element.Thunder: return thunder;
                case Element.Ice: return ice;
                case Element.Leaf: return leaf;
                case Element.Gravity: return gravity;
                case Element.Light: return light;
                case Element.Shadow: return shadow;
                default: return none;
            }
        }
    }
}
