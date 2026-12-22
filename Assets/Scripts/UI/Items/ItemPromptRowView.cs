using FrameBlast.Items;
using TMPro;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>近くに落ちているアイテム 1 つの表示</summary>
    public class ItemPromptRowView : MonoBehaviour
    {
        [SerializeField] ItemIconView icon;
        [SerializeField] TMP_Text nameLabel;
        [SerializeField] CanvasGroup group;
        [Tooltip("いちばん近い（次に拾う）ものでないときの濃さ")]
        [SerializeField, Range(0f, 1f)] float otherAlpha = 0.6f;

        ItemPickup shown;

        public void Show(ItemPickup pickup, bool isNext)
        {
            group.alpha = isNext ? 1f : otherAlpha;
            if (shown == pickup) return;
            shown = pickup;
            icon.Show(pickup.Item);
            nameLabel.text = pickup.Count > 1 ? $"{pickup.Item.DisplayName}　×{pickup.Count}" : pickup.Item.DisplayName;
        }
    }
}
