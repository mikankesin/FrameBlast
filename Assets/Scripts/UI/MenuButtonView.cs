using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>
    /// 縦に並ぶメニューの 1 行（タイトル・ポーズ）。選んでいると、帯が明るくなり、縁と印が出る。
    /// マウスを乗せても、キーやスティックで動かしても、同じように選べる。
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class MenuButtonView : MonoBehaviour, ISelectHandler, IDeselectHandler, IPointerEnterHandler
    {
        [SerializeField] TMP_Text label;
        [Tooltip("選んでいるときに出す印")]
        [SerializeField] CanvasGroup mark;
        [Tooltip("後ろの帯")]
        [SerializeField] Image background;
        [Header("ふだん")]
        [SerializeField] Color normalColor = new Color(0.93f, 0.9f, 0.85f);
        [SerializeField] Color normalBackground = new Color(0.1f, 0.13f, 0.2f, 0.7f);
        [Header("選んでいるとき")]
        [SerializeField] Color selectedColor = new Color(0.23f, 0.26f, 0.33f);
        [SerializeField] Color selectedBackground = new Color(0.93f, 0.9f, 0.85f);
        [Tooltip("選んだとき、文字が右に動く幅")]
        [SerializeField] float selectedShift = 8f;
        [SerializeField, Min(0.01f)] float changeTime = 0.12f;

        Button button;
        Vector2 labelPosition;
        bool selected;
        float amount;

        /// <summary>決定したとき</summary>
        public event Action Clicked;

        void Awake()
        {
            button = GetComponent<Button>();
            button.onClick.AddListener(() => Clicked?.Invoke());
            labelPosition = label.rectTransform.anchoredPosition;
        }

        void OnEnable()
        {
            amount = 0f;
            Apply();
        }

        void OnDisable()
        {
            selected = false;
        }

        /// <summary>これを選んだ状態にする</summary>
        public void Select() => button.Select();

        public void OnSelect(BaseEventData eventData) => selected = true;
        public void OnDeselect(BaseEventData eventData) => selected = false;

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (button.IsInteractable()) button.Select();
        }

        void Update()
        {
            float target = selected ? 1f : 0f;
            if (Mathf.Approximately(amount, target)) return;
            amount = Mathf.MoveTowards(amount, target, Time.unscaledDeltaTime / changeTime);
            Apply();
        }

        void Apply()
        {
            mark.alpha = amount;
            label.color = Color.Lerp(normalColor, selectedColor, amount);
            background.color = Color.Lerp(normalBackground, selectedBackground, amount);
            label.rectTransform.anchoredPosition = labelPosition + Vector2.right * (selectedShift * amount);
        }
    }
}
