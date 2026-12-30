using FrameBlast.Combat;
using FrameBlast.Effects;
using UnityEngine;

namespace FrameBlast.Skills
{
    /// <summary>狙った場所に、しばらく残る雲を出す。中にいる敵に当たり続ける</summary>
    [RequireComponent(typeof(LingeringCloud))]
    public class SkillCloud : SkillEffect
    {
        [Header("出す場所")]
        [Tooltip("届く距離（m）")]
        [SerializeField, Min(1f)] float maxRange = 15f;
        [Tooltip("地面からの高さ（m）")]
        [SerializeField, Min(0f)] float height = 0.8f;

        [Tooltip("雲が出たときに、地面に出すもの")]
        [SerializeField] OneShotEffect releaseEffect;

        protected override void OnPlay()
        {
            Vector3 origin = Cast.Caster.position;
            Vector3 position = origin + Vector3.ClampMagnitude(Flat(Cast.AimPoint - origin), maxRange);
            position.y = Cast.AimPoint.y;
            if (TryFindGround(position, out float ground)) position.y = ground;
            transform.position = position + Vector3.up * height;
            PlayGroundEffect(releaseEffect, transform.position, 0.8f);
            GetComponent<LingeringCloud>().Release(Cast.CreateHit(Vector3.zero), false, Reach);
        }
    }
}
