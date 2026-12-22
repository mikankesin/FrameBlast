using UnityEngine;

namespace FrameBlast.Enemies
{
    /// <summary>敵の目。相手が見えているかを調べる</summary>
    public class EnemySenses : MonoBehaviour
    {
        [Tooltip("目の位置。空なら、このオブジェクトの 0.8 m 上")]
        [SerializeField] Transform eye;
        [Tooltip("視線をさえぎるレイヤー")]
        [SerializeField] LayerMask sightMask = ~0;

        static readonly RaycastHit[] hits = new RaycastHit[16];

        Vector3 EyePosition => eye != null ? eye.position : transform.position + Vector3.up * 0.8f;

        /// <summary>相手に気づけるか（近ければ向きに関係なく、遠ければ前を向いているときだけ）</summary>
        public bool CanNotice(Transform target, Vector3 targetPoint, EnemyData data)
        {
            Vector3 to = targetPoint - EyePosition;
            float distance = to.magnitude;
            if (distance > Mathf.Max(data.sightRange, data.senseRange)) return false;

            if (distance > data.senseRange)
            {
                to.y = 0f;
                if (Vector3.Angle(transform.forward, to) > data.sightAngle * 0.5f) return false;
            }
            return HasLineOfSight(target, targetPoint);
        }

        /// <summary>相手との間に、さえぎる物がないか</summary>
        public bool HasLineOfSight(Transform target, Vector3 targetPoint)
        {
            Vector3 from = EyePosition;
            Vector3 to = targetPoint - from;
            int count = Physics.RaycastNonAlloc(from, to.normalized, hits, to.magnitude, sightMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                Transform other = hits[i].transform;
                if (other.IsChildOf(transform) || other.IsChildOf(target)) continue;
                // ほかの敵は、視線をさえぎらない
                if (other.GetComponentInParent<EnemyBrain>() != null) continue;
                return false;
            }
            return true;
        }
    }
}
