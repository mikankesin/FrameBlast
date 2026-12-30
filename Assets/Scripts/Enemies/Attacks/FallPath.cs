using FrameBlast.Combat;
using UnityEngine;

namespace FrameBlast.Enemies
{
    /// <summary>上から、だんだん速くなりながら、決まった時間で落ちる道すじ</summary>
    public class FallPath : IProjectilePath
    {
        readonly Vector3 from;
        readonly Vector3 to;
        readonly float time;
        float age;

        public FallPath(Vector3 from, Vector3 to, float time)
        {
            this.from = from;
            // 地面に必ず当たるように、少し下まで落とす
            this.to = to + Vector3.down * 0.3f;
            this.time = time;
        }

        public bool IsSolid => true;
        public bool HitsScenery => age > time * 0.35f;
        public bool IsFinished => age >= time;

        public Vector3 Advance(float deltaTime)
        {
            age += deltaTime;
            float t = Mathf.Clamp01(age / time);
            return Vector3.Lerp(from, to, t * t);
        }
    }
}
