using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>写真の絵を、枠の比率に合わせて真ん中で切り取って出す（つぶれないように）</summary>
    public static class PhotoPictureFitter
    {
        static readonly Color missingColor = new Color(0.2f, 0.2f, 0.22f);

        public static void Show(RawImage picture, Texture image)
        {
            if (picture == null) return;
            picture.texture = image;
            picture.color = image != null ? Color.white : missingColor;
            if (image == null) return;

            Rect area = picture.rectTransform.rect;
            if (area.width <= 0f || area.height <= 0f) return;
            float ratio = (float)image.width / image.height / (area.width / area.height);
            picture.uvRect = ratio > 1f
                ? new Rect((1f - 1f / ratio) * 0.5f, 0f, 1f / ratio, 1f)
                : new Rect(0f, (1f - ratio) * 0.5f, 1f, ratio);
        }
    }
}
