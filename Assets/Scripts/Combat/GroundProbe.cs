using UnityEngine;

namespace FrameBlast.Combat
{
    /// <summary>地面や壁を調べる。敵・プレイヤー・仕掛け・弾は、ないものとして扱う</summary>
    public static class GroundProbe
    {
        static readonly RaycastHit[] hits = new RaycastHit[24];

        /// <summary>from の真下（distance m まで）で、いちばん高い地面。なければ false</summary>
        public static bool TryFind(Vector3 from, float distance, out RaycastHit ground) => TryCast(from, Vector3.down, distance, out ground);

        /// <summary>from から direction の向きで、最初に当たる地面や壁。なければ false</summary>
        public static bool TryCast(Vector3 from, Vector3 direction, float distance, out RaycastHit nearest)
        {
            nearest = default;
            float best = float.MaxValue;
            int count = Physics.RaycastNonAlloc(from, direction, hits, distance, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                if (hits[i].distance >= best || !IsScenery(hits[i].collider)) continue;
                best = hits[i].distance;
                nearest = hits[i];
            }
            return best < float.MaxValue;
        }

        /// <summary>from と to の間を、地面や壁がさえぎっているか</summary>
        public static bool IsBlocked(Vector3 from, Vector3 to)
        {
            Vector3 way = to - from;
            return TryCast(from, way.normalized, way.magnitude, out _);
        }

        /// <summary>地面や壁か</summary>
        public static bool IsScenery(Collider collider)
        {
            return !(collider is CharacterController) && collider.GetComponentInParent<IHittable>() == null;
        }
    }
}
