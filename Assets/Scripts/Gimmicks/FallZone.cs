using System;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Gimmicks
{
    /// <summary>
    /// 穴の底。落ちてきたプレイヤーを、最後に立っていた側の戻る場所へ戻す（PlayerFall）。
    /// 戻る場所のそば（arriveRadius）に立つと、そこが次に戻る場所になる。動く床に乗っただけでは変わらない。
    /// </summary>
    [RequireComponent(typeof(BoxCollider))]
    public class FallZone : MonoBehaviour
    {
        [Tooltip("戻る場所と、戻ったときの向き。最初のものが、始まりの戻る場所")]
        [SerializeField] Transform[] returnPoints = new Transform[0];
        [Tooltip("戻る場所にこれだけ近づいて立つと、そこに着いたとみなす（m）")]
        [SerializeField, Min(0.1f)] float arriveRadius = 3.5f;

        Transform current;
        PlayerMovement player;

        void Awake()
        {
            current = returnPoints[0];
        }

        void Update()
        {
            if (player == null)
            {
                if (PlayerHitReceiver.Current == null) return;
                player = PlayerHitReceiver.Current.GetComponent<PlayerMovement>();
            }
            if (!player.IsGrounded) return;

            Vector3 position = player.transform.position;
            Transform near = Array.Find(returnPoints, p => (p.position - position).sqrMagnitude <= arriveRadius * arriveRadius);
            if (near != null) current = near;
        }

        void OnTriggerStay(Collider other)
        {
            if (other.TryGetComponent(out PlayerFall fall)) fall.ReturnTo(current);
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            foreach (Transform point in returnPoints)
            {
                if (point == null) continue;
                Gizmos.DrawWireSphere(point.position, arriveRadius);
                Gizmos.DrawRay(point.position + Vector3.up, point.forward);
            }
        }
    }
}
