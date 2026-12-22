using FrameBlast.Items;
using TMPro;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>遊んでいるときに出す、ボタンで使う回復アイテム（絵・ボタン・残りの数）。持っていなければ薄くする</summary>
    public class HealingItemView : MonoBehaviour
    {
        [SerializeField] HealingItemUser user;
        [SerializeField] PlayerInventory inventory;
        [SerializeField] ItemIconView icon;
        [SerializeField] TMP_Text keyLabel;
        [SerializeField] TMP_Text countLabel;
        [SerializeField] CanvasGroup group;
        [Tooltip("1 つも持っていないときの濃さ")]
        [SerializeField, Range(0f, 1f)] float emptyAlpha = 0.45f;

        void Start()
        {
            inventory.Changed += Refresh;
            icon.Show(user.QuickItem);
            keyLabel.text = user.ButtonName;
            Refresh();
        }

        void OnDestroy()
        {
            if (inventory != null) inventory.Changed -= Refresh;
        }

        void Refresh()
        {
            int count = inventory.CountOf(user.QuickItem);
            countLabel.text = count.ToString();
            group.alpha = count > 0 ? 1f : emptyAlpha;
        }
    }
}
