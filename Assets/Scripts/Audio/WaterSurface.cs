using System.Collections.Generic;
using UnityEngine;

namespace FrameBlast.Audio
{
    /// <summary>水面。足がこれより低いところにあれば、足音を水の音にする。水面のメッシュに付ける</summary>
    [RequireComponent(typeof(Renderer))]
    public class WaterSurface : MonoBehaviour
    {
        static readonly List<WaterSurface> active = new List<WaterSurface>();

        Bounds bounds;

        void OnEnable()
        {
            bounds = GetComponent<Renderer>().bounds;
            active.Add(this);
        }

        void OnDisable() => active.Remove(this);

        /// <summary>point が、どれかの水面より下にあるか</summary>
        public static bool IsUnderWater(Vector3 point)
        {
            foreach (WaterSurface water in active)
            {
                Bounds b = water.bounds;
                if (point.y < b.max.y && point.x > b.min.x && point.x < b.max.x && point.z > b.min.z && point.z < b.max.z) return true;
            }
            return false;
        }
    }
}
