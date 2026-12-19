using FrameBlast.Combat;
using FrameBlast.Photography;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>手札の写真 1 枚の表示。名前・写りの良さ・構図と、属性の色を出す</summary>
    public class PhotoCardView : MonoBehaviour
    {
        [Tooltip("属性の色に染める帯")]
        [SerializeField] Image elementBar;
        [Tooltip("被写体の名前")]
        [SerializeField] TMP_Text title;
        [Tooltip("写りの良さ・部位・方向など")]
        [SerializeField] TMP_Text detail;
        [Tooltip("選んでいるときだけ表示する枠")]
        [SerializeField] GameObject selectedFrame;
        [Tooltip("選んでいるときの大きさ")]
        [SerializeField, Min(1f)] float selectedScale = 1.1f;

        public void Bind(Photo photo, bool selected)
        {
            if (elementBar != null) elementBar.color = ElementColors.For(photo.Element);
            if (title != null) title.text = photo.Subject.DisplayName;
            if (detail != null) detail.text = PhotoLabels.Detail(photo);
            if (selectedFrame != null) selectedFrame.SetActive(selected);
            transform.localScale = Vector3.one * (selected ? selectedScale : 1f);
        }
    }
}
