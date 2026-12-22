using FrameBlast.Combat;
using FrameBlast.Items;
using FrameBlast.Photography;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>アイテムの絵。後ろを珍しさの色にする。写真も出せて、そのときは後ろを属性の色にする</summary>
    public class ItemIconView : MonoBehaviour
    {
        [SerializeField] Image icon;
        [Tooltip("写真の絵。写真を並べない画面では空でよい")]
        [SerializeField] RawImage picture;
        [Tooltip("珍しさの色を付ける背景")]
        [SerializeField] Image background;
        [Tooltip("背景の明るさ")]
        [SerializeField, Range(0f, 1f)] float backgroundBrightness = 0.55f;

        public void Show(ItemData item)
        {
            icon.sprite = item.Icon;
            icon.enabled = item.Icon != null;
            if (picture != null) picture.enabled = false;
            Tint(item.Rarity.Color());
        }

        public void Show(Photo photo)
        {
            icon.enabled = false;
            if (picture != null)
            {
                picture.enabled = true;
                PhotoPictureFitter.Show(picture, photo.Image);
            }
            Tint(ElementColors.For(photo.Element));
        }

        void Tint(Color tint)
        {
            Color color = tint * backgroundBrightness;
            color.a = background.color.a;
            background.color = color;
        }
    }
}
