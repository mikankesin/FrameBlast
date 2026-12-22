using FrameBlast.Combat;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Enemies
{
    /// <summary>跳びかかる攻撃。決まった時間の間だけ、前の丸い範囲に当たり判定が出る</summary>
    public class EnemyLungeAttack : EnemyAttack
    {
        [Header("当たり判定")]
        [Tooltip("当たり判定が出ている時間の範囲（始まってからの秒）")]
        [SerializeField] Vector2 hitWindow = new Vector2(0.38f, 0.62f);
        [Tooltip("当たり判定の中心（敵から見た位置、m）")]
        [SerializeField] Vector3 hitOffset = new Vector3(0f, 0.6f, 1.3f);
        [Tooltip("当たり判定の半径（m）")]
        [SerializeField, Min(0.01f)] float hitRadius = 0.75f;

        static readonly Collider[] overlaps = new Collider[16];

        bool hasHit;

        protected override void OnBegin()
        {
            hasHit = false;
        }

        protected override void OnTick(PlayerHitReceiver target)
        {
            if (hasHit || target == null || Elapsed < hitWindow.x || Elapsed > hitWindow.y) return;

            int count = Physics.OverlapSphereNonAlloc(transform.TransformPoint(hitOffset), hitRadius, overlaps, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                if (!overlaps[i].transform.IsChildOf(target.transform)) continue;
                hasHit = true;
                target.ReceiveHit(new Hit(damage, Element.None, 1f, transform.forward, gameObject));
                return;
            }
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.2f, 0.2f, 0.8f);
            Gizmos.DrawWireSphere(transform.TransformPoint(hitOffset), hitRadius);
        }
    }
}
