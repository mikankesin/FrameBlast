using System;
using FrameBlast.Combat;
using UnityEngine;

namespace FrameBlast.Enemies
{
    /// <summary>曲がりながら相手を通り過ぎ、折り返して、相手を通って手元に戻る道すじ</summary>
    public class BoomerangPath : IProjectilePath
    {
        readonly Transform owner;
        readonly Transform target;
        readonly Vector3 aimOffset;
        readonly float speed;
        readonly float side;

        Vector3 from;
        Vector3 bend;
        Vector3 to;
        float legTime;
        float age;
        bool isReturning;
        bool isDone;

        /// <summary>手元まで戻ったとき</summary>
        public event Action Returned;

        public bool IsSolid => true;
        public bool HitsScenery => true;
        public bool IsFinished => false;

        /// <summary>side は、行きにふくらむ向き（1 が右、-1 が左）。overshoot は、通り過ぎる距離と、ふくらむ幅（m）</summary>
        public BoomerangPath(Transform owner, Transform target, Vector3 aimOffset, float side, float speed, Vector2 overshoot)
        {
            this.owner = owner;
            this.target = target;
            this.aimOffset = aimOffset;
            this.side = side;
            this.speed = speed;
            Vector3 pass = target.position + aimOffset;
            Vector3 forward = pass - owner.position;
            forward.y = 0f;
            forward.Normalize();
            Vector3 right = Vector3.Cross(Vector3.up, forward);
            Vector3 far = pass + forward * overshoot.x - right * side * overshoot.y;
            StartLeg(owner.position, pass, far);
        }

        /// <summary>start から pass を通って end へ行く弧を決める</summary>
        void StartLeg(Vector3 start, Vector3 pass, Vector3 end)
        {
            from = start;
            to = end;
            // 相手までの割合が片寄っていても、ふくらみすぎないようにする
            Vector3 middle = (start + end) * 0.5f;
            bend = middle + Vector3.ClampMagnitude((pass - middle) * 2f, Vector3.Distance(start, end) * 0.9f);
            legTime = Mathf.Max(0.2f, (Vector3.Distance(from, bend) + Vector3.Distance(bend, to) + Vector3.Distance(from, to)) * 0.5f / speed);
            age = 0f;
        }

        public Vector3 Advance(float deltaTime)
        {
            if (isDone) return to;
            age += deltaTime;
            if (age >= legTime)
            {
                if (isReturning)
                {
                    isDone = true;
                    Returned?.Invoke();
                    return to;
                }
                isReturning = true;
                Vector3 home = owner != null ? owner.position : from;
                StartLeg(to, target != null ? target.position + aimOffset : bend, home);
            }
            float t = age / legTime;
            float rest = 1f - t;
            return rest * rest * from + 2f * rest * t * bend + t * t * to;
        }
    }
}
