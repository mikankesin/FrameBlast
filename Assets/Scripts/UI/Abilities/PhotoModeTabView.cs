using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>ファインダーに出す、写真のモード 1 つ分。幅は文字の長さに合わせる</summary>
    public class PhotoModeTabView : MonoBehaviour
    {
        [SerializeField] TMP_Text label;
        [Tooltip("選んでいるときだけ出す下地")]
        [SerializeField] GameObject selectedBack;
        [SerializeField] LayoutElement layout;
        [Tooltip("文字の左右の余白の合計")]
        [SerializeField, Min(0f)] float padding = 36f;
        [SerializeField] Color normalColor = new Color(1f, 1f, 1f, 0.7f);
        [SerializeField] Color selectedColor = new Color(0.12f, 0.13f, 0.2f);

        public void SetTitle(string title)
        {
            label.text = title;
            layout.preferredWidth = label.GetPreferredValues(title).x + padding;
        }

        public void SetSelected(bool selected)
        {
            selectedBack.SetActive(selected);
            label.color = selected ? selectedColor : normalColor;
        }
    }
}
