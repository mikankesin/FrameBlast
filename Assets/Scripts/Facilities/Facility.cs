using System.Collections.Generic;
using UnityEngine;

namespace FrameBlast.Facilities
{
    /// <summary>近づいて使う施設（お店・作業台・宝箱）の、共通の部分</summary>
    public abstract class Facility : MonoBehaviour
    {
        static readonly List<Facility> active = new List<Facility>();

        /// <summary>今シーンにある施設</summary>
        public static IReadOnlyList<Facility> Active => active;

        [Tooltip("画面に出す名前")]
        [SerializeField] string displayName;
        [Tooltip("近づいたときに出す、できることの説明。例：買う・売る")]
        [SerializeField] string actionText;
        [Tooltip("使うときに立つ場所の中心。空なら、このオブジェクトの位置")]
        [SerializeField] Transform usePoint;
        [Tooltip("この距離まで近づくと使える（m）")]
        [SerializeField, Min(0.1f)] float reach = 2.4f;

        public string DisplayName => displayName;
        public string ActionText => actionText;
        public float Reach => reach;
        public Vector3 UsePosition => usePoint != null ? usePoint.position : transform.position;

        /// <summary>使われたときにすること。画面を開くだけの施設は、何もしなくてよい（FacilityMenu が開く）</summary>
        public virtual void Use() { }

        void OnEnable()
        {
            active.Add(this);
        }

        void OnDisable()
        {
            active.Remove(this);
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(UsePosition, reach);
        }
    }
}
