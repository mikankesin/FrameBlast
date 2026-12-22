using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>お店と作業台の画面で、できることを切り替えるタブ</summary>
    public class TradeTabView : MonoBehaviour
    {
        [SerializeField] Button button;
        [SerializeField] TMP_Text label;
        [Tooltip("選んでいるときだけ出す目印")]
        [SerializeField] GameObject selectedMark;

        public event Action Clicked;

        public GameObject SelectObject => button.gameObject;

        void Awake()
        {
            button.onClick.AddListener(() => Clicked?.Invoke());
        }

        public void Show(string title, bool selected)
        {
            label.text = title;
            selectedMark.SetActive(selected);
        }
    }
}
