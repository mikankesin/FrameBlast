using System.Collections.Generic;
using FrameBlast.Combat;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Gimmicks
{
    /// <summary>
    /// 【1. 属性で動かす】凍る水面。氷が当たったところに、乗れる氷（IceFloe）が張る。
    /// 水面に、Is Trigger を入れた BoxCollider と ShotSurface を付けて使う。人は通り抜け、弾だけが当たる。
    /// </summary>
    [RequireComponent(typeof(BoxCollider), typeof(ShotSurface))]
    public class FreezableWater : MonoBehaviour, IHittable, IPhotoSpot
    {
        [SerializeField] IceFloe floePrefab;
        [Tooltip("氷が残る時間（秒）。写りの悪い写真のときと、良い写真のとき")]
        [SerializeField] Vector2 lifetimeRange = new Vector2(9f, 18f);
        [Tooltip("前に張った氷にこれより近いと、新しく張らずに、その氷が残る時間を延ばす（m）")]
        [SerializeField, Min(0f)] float mergeDistance = 1.1f;
        [Tooltip("氷を張れることを知らせる印を、見ている人のどれだけ前に出すか（m）")]
        [SerializeField, Min(0f)] float markDistance = 4f;

        readonly List<IceFloe> floes = new List<IceFloe>();
        BoxCollider area;

        void Awake()
        {
            area = GetComponent<BoxCollider>();
        }

        void OnEnable() => PhotoSpots.Add(this);

        void OnDisable() => PhotoSpots.Remove(this);

        AimTarget IPhotoSpot.Target => null;

        public bool Wants(Photo photo) => photo.Element == Element.Ice;

        public Vector3 MarkPoint(Transform viewer) => OnSurface(viewer.position + viewer.forward * markDistance);

        public void ReceiveHit(Hit hit)
        {
            if (hit.Element != Element.Ice) return;
            float lifetime = Mathf.Lerp(lifetimeRange.x, lifetimeRange.y, hit.Potency);
            Vector3 point = OnSurface(hit.Point);

            floes.RemoveAll(floe => floe == null);
            foreach (IceFloe floe in floes)
            {
                if (Vector3.Distance(floe.transform.position, point) > mergeDistance) continue;
                floe.Extend(lifetime);
                return;
            }

            IceFloe created = Instantiate(floePrefab, point, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f));
            created.Extend(lifetime);
            floes.Add(created);
        }

        /// <summary>point を、岸にめり込まない水面の上に直す</summary>
        Vector3 OnSurface(Vector3 point)
        {
            Bounds b = area.bounds;
            float margin = Mathf.Min(floePrefab.Radius * 0.9f, Mathf.Min(b.extents.x, b.extents.z));
            return new Vector3(
                Mathf.Clamp(point.x, b.min.x + margin, b.max.x - margin),
                b.max.y,
                Mathf.Clamp(point.z, b.min.z + margin, b.max.z - margin));
        }
    }
}
