using System.Collections.Generic;
using UnityEngine;

namespace FrameBlast.Travel
{
    /// <summary>
    /// 地図から移動できる場所。目印を一度写真に収めると、移動できるようになる（TravelLog が見張る）。
    /// 目印そのものは被写体（PhotoSubject）にしないので、ほかの写真の主役を奪わない。
    /// </summary>
    public class TravelPoint : MonoBehaviour
    {
        /// <summary>目印の中心から、これより手前で当たった壁は、目印の一部とみなす（大きさに対する割合）</summary>
        const float OwnSurface = 1.25f;
        /// <summary>画面のふちから、これより内側に中心が入っていれば写っている（画面の割合）</summary>
        const float FrameMargin = 0.08f;

        static readonly List<TravelPoint> active = new List<TravelPoint>();

        [Tooltip("識別用の名前。セーブに残るので、一度決めたら変えない")]
        [SerializeField] string id;
        [SerializeField] string displayName;
        [Tooltip("名前の上に出す、小さい見出し（区画の名前など）")]
        [SerializeField] string region;
        [SerializeField, TextArea] string summary;
        [Tooltip("ダンジョンの入口か。地図の印の色が変わる")]
        [SerializeField] bool isDungeon;
        [Tooltip("写真に撮らなくても、初めから移動できるか")]
        [SerializeField] bool knownFromStart;
        [Tooltip("移動したときに立つ場所と向き")]
        [SerializeField] Transform arrival;

        [Header("写ったとみなす条件")]
        [Tooltip("目印の中心")]
        [SerializeField] Transform center;
        [Tooltip("目印の大きさ（中心からの半径、m）")]
        [SerializeField, Min(0.5f)] float radius = 6f;
        [Tooltip("これより遠くから撮っても数えない（m）")]
        [SerializeField, Min(1f)] float maxDistance = 90f;
        [Tooltip("画面の高さに対して、これより小さく写っていると数えない")]
        [SerializeField, Range(0.02f, 1f)] float minScreenHeight = 0.16f;

        /// <summary>今のシーンにある場所</summary>
        public static IReadOnlyList<TravelPoint> Active => active;

        public string Id => id;
        public string DisplayName => displayName;
        public string Region => region;
        public string Summary => summary;
        public bool IsDungeon => isDungeon;
        public bool KnownFromStart => knownFromStart;
        /// <summary>地図の印を出す場所</summary>
        public Vector3 Position => center.position;
        public Vector3 ArrivalPosition => arrival.position;
        public float ArrivalYaw => arrival.eulerAngles.y;

        void OnEnable() => active.Add(this);

        void OnDisable() => active.Remove(this);

        /// <summary>今 view の画面に、この目印が写っているか</summary>
        public bool IsInFrame(Camera view, LayerMask occlusionMask)
        {
            Vector3 viewport = view.WorldToViewportPoint(center.position);
            if (viewport.z <= 0f || viewport.z > maxDistance) return false;
            if (viewport.x < FrameMargin || viewport.x > 1f - FrameMargin || viewport.y < FrameMargin || viewport.y > 1f - FrameMargin) return false;

            float screenHeight = 2f * viewport.z * Mathf.Tan(view.fieldOfView * 0.5f * Mathf.Deg2Rad);
            if (radius * 2f / screenHeight < minScreenHeight) return false;

            if (!Physics.Linecast(view.transform.position, center.position, out RaycastHit hit, occlusionMask, QueryTriggerInteraction.Ignore)) return true;
            return Vector3.Distance(hit.point, center.position) <= radius * OwnSurface;
        }

        void OnDrawGizmosSelected()
        {
            if (center != null)
            {
                Gizmos.color = new Color(1f, 0.85f, 0.4f);
                Gizmos.DrawWireSphere(center.position, radius);
            }
            if (arrival == null) return;
            Gizmos.color = new Color(0.5f, 0.8f, 1f);
            Gizmos.DrawWireSphere(arrival.position, 0.3f);
            Gizmos.DrawRay(arrival.position, arrival.forward);
        }
    }
}
