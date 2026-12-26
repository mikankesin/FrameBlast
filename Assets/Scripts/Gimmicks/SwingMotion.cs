using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Gimmicks
{
    /// <summary>振り子のように揺れ続ける。つるす点を中心に置く</summary>
    public class SwingMotion : GimmickMotion
    {
        [Tooltip("揺れる軸（自分から見た向き）")]
        [SerializeField] Vector3 axis = Vector3.forward;
        [Tooltip("片側に傾く角度（度）")]
        [SerializeField, Range(0f, 90f)] float angle = 50f;
        [Tooltip("1 往復の時間（秒）")]
        [SerializeField, Min(0.1f)] float period = 2.6f;
        [Tooltip("始まりのずれ（0〜1）。並べて置くときに変える")]
        [SerializeField, Range(0f, 1f)] float startPhase;

        Quaternion rest;
        float time;

        public override PhotoMotion Kind => PhotoMotion.Swing;

        protected override void Awake()
        {
            base.Awake();
            rest = transform.localRotation;
            time = startPhase * period;
            Place();
        }

        protected override void Advance(float deltaTime)
        {
            time = Mathf.Repeat(time + deltaTime, period);
            Place();
        }

        void Place()
        {
            transform.localRotation = rest * Quaternion.AngleAxis(Mathf.Sin(time / period * 2f * Mathf.PI) * angle, axis);
        }
    }
}
