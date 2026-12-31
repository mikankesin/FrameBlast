using System;
using UnityEngine;

namespace FrameBlast.Player
{
    /// <summary>揺れものが体に食いこまないようにする、当たりの形（2 点を結ぶカプセル）</summary>
    [Serializable]
    public class SwayCollider
    {
        [Tooltip("付いていく骨")]
        public Transform bone;
        [Tooltip("カプセルの先になる骨。空なら球になる")]
        public Transform tip;
        [Min(0f)] public float radius = 0.08f;

        /// <summary>point が中に入っていたら、外へ押し出した位置を返す</summary>
        public Vector3 PushOut(Vector3 point, float pointRadius)
        {
            if (bone == null) return point;
            Vector3 start = bone.position;
            Vector3 center = start;
            if (tip != null)
            {
                Vector3 line = tip.position - start;
                center = start + line * Mathf.Clamp01(Vector3.Dot(point - start, line) / Mathf.Max(line.sqrMagnitude, 1e-6f));
            }
            Vector3 away = point - center;
            float distance = away.magnitude;
            float limit = radius + pointRadius;
            return distance >= limit || distance < 1e-5f ? point : center + away * (limit / distance);
        }
    }
}
