using FrameBlast.Items;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>アイテムの絵。後ろを珍しさの色にする</summary>
    public class ItemIconView : MonoBehaviour
    {
        [SerializeField] Image icon;
        [Tooltip("珍しさの色を付ける背景")]
        [SerializeField] Image background;
        [Tooltip("背景の明るさ")]
        [SerializeField, Range(0f, 1f)] float backgroundBrightness = 0.55f;

        public void Show(ItemData item)
        {
            icon.sprite = item.Icon;
            icon.enabled = item.Icon != null;
            Color color = item.Rarity.Color() * backgroundBrightness;
            color.a = background.color.a;
            background.color = color;
        }
    }
}
