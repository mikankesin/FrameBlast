using FrameBlast.Combat;
using UnityEngine;

namespace FrameBlast.Bosses
{
    /// <summary>【刻みの番人】背中の核だけが弱点。後ろから当てる（背中を撮った写真を撃つ）と効く</summary>
    public class BackArmor : BossArmor
    {
        [Header("弱点")]
        [Tooltip("真後ろから、この角度までに当たれば弱点（度）")]
        [SerializeField, Range(0f, 90f)] float backAngle = 60f;

        protected override bool IsWeakTo(in Hit hit)
        {
            Vector3 direction = new Vector3(hit.Direction.x, 0f, hit.Direction.z);
            return direction.sqrMagnitude > 0.0001f && Vector3.Angle(direction, transform.forward) <= backAngle;
        }
    }
}
