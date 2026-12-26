using FrameBlast.Combat;
using UnityEngine;

namespace FrameBlast.Gimmicks
{
    /// <summary>当たると痛い、動く仕掛け（振り子の丸太など）。止まっている間は痛くない。Is Trigger を入れたコライダーと一緒に付ける</summary>
    [RequireComponent(typeof(Collider), typeof(Rigidbody))]
    public class MovingHazard : MonoBehaviour
    {
        [SerializeField] GimmickMotion motion;
        [SerializeField, Min(0f)] float damage = 12f;
        [Tooltip("次に当たるまでの時間（秒）")]
        [SerializeField, Min(0.1f)] float interval = 1f;

        float nextTime;

        void OnTriggerStay(Collider other)
        {
            // 弾だけが当たる水面などは、人ではない
            if (Time.time < nextTime || !motion.IsMoving || other.isTrigger) return;
            IHittable victim = other.GetComponentInParent<IHittable>();
            if (victim == null || victim is GimmickTarget) return;

            nextTime = Time.time + interval;
            Vector3 push = other.transform.position - transform.position;
            push.y = 0f;
            victim.ReceiveHit(new Hit(damage, Element.None, 1f, push.normalized, gameObject));
        }
    }
}
