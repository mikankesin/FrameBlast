using FrameBlast.Photography;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>手札の写真 1 枚の表示。撮った絵だけを出し、名前や属性などの情報は出さない。まとめて撃つ印が付いていれば、撃つ順の番号を出す</summary>
    public class PhotoCardView : MonoBehaviour
    {
        [Tooltip("撮った絵")]
        [SerializeField] RawImage picture;
        [Tooltip("選んでいるときだけ表示する枠")]
        [SerializeField] GameObject selectedFrame;
        [Tooltip("選んでいるときの大きさ")]
        [SerializeField, Min(1f)] float selectedScale = 1.1f;
        [Tooltip("まとめて撃つ印が付いているときだけ表示する目印")]
        [SerializeField] GameObject markBadge;
        [Tooltip("印の目印に出す、撃つ順の番号")]
        [SerializeField] TMP_Text markNumber;

        /// <param name="markOrder">印を付けた順番（0 から）。付いていなければ -1</param>
        public void Bind(Photo photo, bool selected, int markOrder)
        {
            ShowPicture(photo.Image);
            if (selectedFrame != null) selectedFrame.SetActive(selected);
            if (markBadge != null) markBadge.SetActive(markOrder >= 0);
            if (markNumber != null && markOrder >= 0) markNumber.text = (markOrder + 1).ToString();
            transform.localScale = Vector3.one * (selected ? selectedScale : 1f);
        }

        /// <summary>絵を、枠の比率に合わせて真ん中で切り取って出す（つぶれないように）</summary>
        void ShowPicture(Texture image)
        {
            if (picture == null) return;
            picture.texture = image;
            picture.color = image != null ? Color.white : new Color(0.2f, 0.2f, 0.22f);
            if (image == null) return;

            Rect area = picture.rectTransform.rect;
            float ratio = (float)image.width / image.height / (area.width / area.height);
            picture.uvRect = ratio > 1f
                ? new Rect((1f - 1f / ratio) * 0.5f, 0f, 1f / ratio, 1f)
                : new Rect(0f, (1f - ratio) * 0.5f, 1f, ratio);
        }
    }
}
