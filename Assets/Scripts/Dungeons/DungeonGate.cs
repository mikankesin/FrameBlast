using System;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Dungeons
{
    /// <summary>ワールドにある、ダンジョンの入口。光に触ると、行き先を選ぶ画面（DungeonMenu）が開く</summary>
    [RequireComponent(typeof(BoxCollider))]
    public class DungeonGate : MonoBehaviour
    {
        /// <summary>シーンが始まってから、これだけたつまでは反応しない（秒）。光の中から始まっても、いきなり開かないように</summary>
        const float StartDelay = 1f;

        /// <summary>プレイヤーが入口に触ったとき</summary>
        public static event Action<DungeonGate> Touched;

        [Tooltip("この入口から行けるダンジョン")]
        [SerializeField] DungeonList dungeons;
        [Tooltip("ダンジョンから戻ったときに立つ場所と向き。光の外に置く")]
        [SerializeField] Transform returnPoint;

        public DungeonList Dungeons => dungeons;
        public Vector3 ReturnPosition => returnPoint.position;
        public float ReturnYaw => returnPoint.eulerAngles.y;

        void OnTriggerEnter(Collider other)
        {
            if (Time.timeSinceLevelLoad < StartDelay || !other.TryGetComponent(out PlayerMovement _)) return;
            Touched?.Invoke(this);
        }

        void OnDrawGizmos()
        {
            if (returnPoint == null) return;
            Gizmos.color = new Color(0.5f, 0.8f, 1f);
            Gizmos.DrawWireSphere(returnPoint.position, 0.3f);
            Gizmos.DrawRay(returnPoint.position, returnPoint.forward);
        }
    }
}
