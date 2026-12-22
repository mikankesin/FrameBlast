using FrameBlast.Combat;
using UnityEngine;

namespace FrameBlast.Items
{
    /// <summary>体力が 0 になったら、アイテムを周りに落とす。敵のプレハブに付け、落とすものを drops で決める</summary>
    [RequireComponent(typeof(Health), typeof(CombatTarget))]
    public class ItemDropper : MonoBehaviour
    {
        static readonly RaycastHit[] hits = new RaycastHit[16];

        [Tooltip("落ちているアイテムのプレハブ")]
        [SerializeField] ItemPickup pickupPrefab;
        [SerializeField] ItemDrop[] drops = new ItemDrop[0];
        [Tooltip("倒れた場所から、落ちるところまでの距離（m）")]
        [SerializeField, Min(0f)] float scatter = 1.4f;

        Health health;
        CombatTarget target;

        void Awake()
        {
            health = GetComponent<Health>();
            target = GetComponent<CombatTarget>();
        }

        void OnEnable()
        {
            health.Died += DropAll;
        }

        void OnDisable()
        {
            health.Died -= DropAll;
        }

        void DropAll()
        {
            Vector3 from = target.AimPoint;
            // 重ならないように、少しずつ向きをずらしながら落とす（137.5 度ずつなら、何個でも均等に散らばる）
            float angle = Random.Range(0f, 360f);
            foreach (ItemDrop drop in drops)
            {
                for (int i = drop.Roll(); i > 0; i--)
                {
                    Toss(drop.Item, from, angle);
                    angle += 137.5f;
                }
            }
        }

        void Toss(ItemData item, Vector3 from, float angle)
        {
            Vector3 offset = Quaternion.Euler(0f, angle, 0f) * Vector3.forward * (scatter * Random.Range(0.75f, 1.25f));
            Vector3 position = transform.position;
            Vector3 normal = Vector3.up;

            // 壁の向こうや、足場のない所に落ちるなら、倒れた場所に落とす
            bool reachable = !TryHit(from, offset.normalized, offset.magnitude, out _);
            if (reachable && TryHit(from + offset, Vector3.down, 6f, out RaycastHit ground)
                || TryHit(from, Vector3.down, 6f, out ground))
            {
                position = ground.point;
                normal = ground.normal;
            }

            ItemPickup pickup = Instantiate(pickupPrefab, position, Quaternion.FromToRotation(Vector3.up, normal));
            pickup.Drop(item, from);
        }

        /// <summary>地面や壁に当たるか。敵・プレイヤーは通す</summary>
        static bool TryHit(Vector3 from, Vector3 direction, float distance, out RaycastHit nearest)
        {
            nearest = default;
            float best = float.PositiveInfinity;
            int count = Physics.RaycastNonAlloc(from, direction, hits, distance, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                if (hits[i].distance >= best || hits[i].collider.GetComponentInParent<IHittable>() != null) continue;
                best = hits[i].distance;
                nearest = hits[i];
            }
            return best < float.PositiveInfinity;
        }
    }
}
