using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Gimmicks
{
    /// <summary>回り続ける（水車・歯車）</summary>
    public class SpinMotion : GimmickMotion
    {
        [Tooltip("回る軸（自分から見た向き）")]
        [SerializeField] Vector3 axis = Vector3.forward;
        [Tooltip("回る速さ（度/秒）")]
        [SerializeField] float degreesPerSecond = 60f;

        public override PhotoMotion Kind => PhotoMotion.Spin;

        protected override void Advance(float deltaTime)
        {
            transform.Rotate(axis, degreesPerSecond * deltaTime, Space.Self);
        }
    }
}
