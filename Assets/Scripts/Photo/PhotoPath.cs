using FrameBlast.Combat;
using UnityEngine;

namespace FrameBlast.Photography
{
    /// <summary>
    /// 撃った写真が飛ぶ、弧の道すじ（3 次ベジェ曲線）。
    /// 相手が動いたら、終わりの場所を合わせ続ける。投げた直後はゆっくりで、着く前にいちばん速くなる。
    /// </summary>
    public class PhotoPath : IProjectilePath
    {
        readonly AimTarget target;
        readonly Vector3 start;
        readonly Vector3 control1;
        readonly Vector3 control2FromEnd;
        readonly float duration;
        readonly float solidFrom;
        readonly bool hitsScenery;
        readonly bool followsTurn;
        readonly Quaternion startFacing;
        Vector3 end;
        Quaternion turn = Quaternion.identity;
        float progress;

        /// <param name="control2FromEnd">終わりの場所から見た、2 つ目の曲げる点</param>
        /// <param name="solidFrom">道すじのどこから、物に当たるか（0〜1）</param>
        /// <param name="hitsScenery">岩や木にも当たるか</param>
        /// <param name="followsTurn">飛んでいる間に相手が向きを変えたら、着く側も一緒に回すか（背中の写真が、必ず背中に当たるように）</param>
        public PhotoPath(AimTarget target, Vector3 start, Vector3 control1, Vector3 control2FromEnd, Vector3 end, float duration, float solidFrom, bool hitsScenery, bool followsTurn = false)
        {
            this.target = target;
            this.start = start;
            this.control1 = control1;
            this.control2FromEnd = control2FromEnd;
            this.end = end;
            this.duration = duration;
            this.solidFrom = solidFrom;
            this.hitsScenery = hitsScenery;
            this.followsTurn = followsTurn && target != null;
            if (this.followsTurn) startFacing = Facing(target);
        }

        public bool IsSolid => Eased >= solidFrom;
        public bool HitsScenery => hitsScenery;
        public bool IsFinished => progress >= 1f;

        float Eased => Mathf.Lerp(progress, progress * progress, 0.45f);

        public Vector3 Advance(float deltaTime)
        {
            progress = Mathf.Min(1f, progress + deltaTime / duration);
            if (target != null && target.CanBeAimed)
            {
                end = target.AimPoint;
                if (followsTurn) turn = Facing(target) * Quaternion.Inverse(startFacing);
            }
            return Evaluate(start, control1, end + turn * control2FromEnd, end, Eased);
        }

        static Quaternion Facing(AimTarget target) => Quaternion.Euler(0f, target.transform.eulerAngles.y, 0f);

        /// <summary>道すじの、およその長さ（m）</summary>
        public static float EstimateLength(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            const int Steps = 12;
            float length = 0f;
            Vector3 previous = a;
            for (int i = 1; i <= Steps; i++)
            {
                Vector3 next = Evaluate(a, b, c, d, i / (float)Steps);
                length += Vector3.Distance(previous, next);
                previous = next;
            }
            return length;
        }

        static Vector3 Evaluate(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float t)
        {
            float u = 1f - t;
            return u * u * u * a + 3f * u * u * t * b + 3f * u * t * t * c + t * t * t * d;
        }
    }
}
