using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>お店と作業台の画面で、できることを切り替えるタブ。幅は文字の長さに合わせる</summary>
    public class TradeTabView : MonoBehaviour
    {
        [SerializeField] Button button;
        [SerializeField] TMP_Text label;
        [Tooltip("選んでいるときだけ出す目印")]
        [SerializeField] GameObject selectedMark;
        [SerializeField] LayoutElement layout;
        [Tooltip("文字の左右の余白の合計")]
        [SerializeField, Min(0f)] float padding = 64f;

        public event Action Clicked;

        public GameObject SelectObject => button.gameObject;

        void Awake()
        {
            button.onClick.AddListener(() => Clicked?.Invoke());
        }

        public void Show(string title, bool selected)
        {
            label.text = title;
            layout.preferredWidth = label.GetPreferredValues(title).x + padding;
            selectedMark.SetActive(selected);
        }
    }
}
