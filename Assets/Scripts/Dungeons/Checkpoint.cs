using System;
using UnityEngine;
using FrameBlast.Player;

namespace FrameBlast.Dungeons
{
    /// <summary>通ると、倒れたあとに戻る場所がここになる。向きは、このオブジェクトの向き</summary>
    [RequireComponent(typeof(BoxCollider))]
    public class Checkpoint : MonoBehaviour
    {
        /// <summary>プレイヤーが通ったとき</summary>
        public event Action<Checkpoint> Passed;

        void OnTriggerEnter(Collider other)
        {
            if (!other.TryGetComponent(out PlayerDefeat defeat)) return;
            defeat.SetRespawn(transform.position, transform.eulerAngles.y);
            Passed?.Invoke(this);
        }

        void OnDrawGizmos()
        {
            Gizmos.color = new Color(0.5f, 1f, 0.6f);
            Gizmos.DrawWireSphere(transform.position, 0.3f);
            Gizmos.DrawRay(transform.position, transform.forward);
        }
    }
}
