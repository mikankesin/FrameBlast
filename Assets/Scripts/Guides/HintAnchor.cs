using UnityEngine;
using FrameBlast.Combat;
using FrameBlast.Items;
using FrameBlast.Player;

namespace FrameBlast.Guides
{
    /// <summary>GuideZone の案内を、画面の決まった場所ではなく、人や物のそばに出す（HintPopView）。GuideZone と同じオブジェクトに付ける</summary>
    [RequireComponent(typeof(GuideZone))]
    public class HintAnchor : MonoBehaviour
    {
        [SerializeField] HintPlace place;
        [Tooltip("アイテムか敵のとき、このオブジェクトからこの距離までのものを探す（m）")]
        [SerializeField, Min(0f)] float searchRadius = 12f;
        [Tooltip("そのものの上に、どれだけ離して出すか（m）")]
        [SerializeField] float height = 0.5f;

        public bool FollowsPlayer => place == HintPlace.Player;

        /// <summary>案内を出す場所（ワールド）。出す相手がいなければ false</summary>
        public bool TryFind(PlayerHitReceiver player, out Vector3 point)
        {
            switch (place)
            {
                case HintPlace.Player:
                    point = player.transform.position + Vector3.up * height;
                    return true;
                case HintPlace.Item: return TryFindItem(player, out point);
                case HintPlace.Enemy: return TryFindEnemy(player, out point);
                default:
                    point = transform.position + Vector3.up * height;
                    return true;
            }
        }

        bool TryFindItem(PlayerHitReceiver player, out Vector3 point)
        {
            point = default;
            // 手が届くところまで来たら、拾うボタン（ItemPromptView）が出るので、ゆずる
            if (player.TryGetComponent(out ItemCollector collector) && collector.Nearby.Count > 0) return false;
            float nearest = searchRadius * searchRadius;
            bool found = false;
            foreach (ItemPickup pickup in ItemPickup.Active)
            {
                float distance = (pickup.transform.position - transform.position).sqrMagnitude;
                if (distance > nearest) continue;
                nearest = distance;
                point = pickup.Center + Vector3.up * height;
                found = true;
            }
            return found;
        }

        bool TryFindEnemy(PlayerHitReceiver player, out Vector3 point)
        {
            point = default;
            float nearest = float.MaxValue;
            bool found = false;
            foreach (CombatTarget enemy in CombatTarget.Active)
            {
                if (enemy.Health.IsDead || (enemy.transform.position - transform.position).sqrMagnitude > searchRadius * searchRadius) continue;
                float distance = (enemy.transform.position - player.transform.position).sqrMagnitude;
                if (distance > nearest) continue;
                nearest = distance;
                Bounds bounds = enemy.GetBounds();
                point = new Vector3(bounds.center.x, bounds.max.y + height, bounds.center.z);
                found = true;
            }
            return found;
        }
    }
}
