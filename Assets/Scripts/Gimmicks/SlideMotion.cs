using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Gimmicks
{
    /// <summary>始まりの場所と travel の先を、行ったり来たりする（動く床）</summary>
    public class SlideMotion : GimmickMotion
    {
        [Tooltip("行き先（親から見た、始まりの場所からの向きと距離、m）")]
        [SerializeField] Vector3 travel = new Vector3(6f, 0f, 0f);
        [Tooltip("片道にかかる時間（秒）")]
        [SerializeField, Min(0.1f)] float travelTime = 3f;
        [Tooltip("両はしで止まっている時間（秒）")]
        [SerializeField, Min(0f)] float waitTime = 0.6f;
        [Tooltip("始まりの位置（0〜1 で行き、1〜2 で帰り）")]
        [SerializeField, Range(0f, 2f)] float startPhase;

        Vector3 origin;
        float time;

        public override PhotoMotion Kind => PhotoMotion.Slide;

        protected override void Awake()
        {
            base.Awake();
            origin = transform.localPosition;
            time = startPhase * (travelTime + waitTime);
            Place();
        }

        protected override void Advance(float deltaTime)
        {
            time = Mathf.Repeat(time + deltaTime, 2f * (travelTime + waitTime));
            Place();
        }

        void Place()
        {
            float leg = travelTime + waitTime;
            bool isReturning = time >= leg;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((isReturning ? time - leg : time) / travelTime));
            transform.localPosition = origin + travel * (isReturning ? 1f - t : t);
        }

        void OnDrawGizmosSelected()
        {
            Vector3 from = Application.isPlaying ? origin : transform.localPosition;
            Gizmos.matrix = transform.parent != null ? transform.parent.localToWorldMatrix : Matrix4x4.identity;
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(from, from + travel);
            Gizmos.DrawWireSphere(from + travel, 0.2f);
        }
    }
}
