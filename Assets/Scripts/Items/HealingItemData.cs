using UnityEngine;

namespace FrameBlast.Items
{
    /// <summary>使うと体力が回復するアイテム</summary>
    [CreateAssetMenu(fileName = "HealingItem", menuName = "FrameBlast/回復アイテム")]
    public class HealingItemData : StackableItemData
    {
        [Tooltip("回復する体力")]
        [SerializeField, Min(1f)] float healAmount = 50f;

        public float HealAmount => healAmount;
    }
}
