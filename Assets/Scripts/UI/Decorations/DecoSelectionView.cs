using System;
using FrameBlast.Decorations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>選んでいるスタンプを囲む枠。角をつまむと大きさと向きが変わり、× で消せる</summary>
    public class DecoSelectionView : MonoBehaviour
    {
        [SerializeField] DecoCanvas canvas;
        [SerializeField] DragHandle handle;
        [SerializeField] Button removeButton;
        [Tooltip("スタンプと枠の間（写真の画面の単位）")]
        [SerializeField, Min(0f)] float margin = 8f;

        DecoMark mark;
        float startSize, startAngle, startDistance, startDirection;

        /// <summary>角をつまんだとき</summary>
        public event Action Grabbed;
        /// <summary>角を引っぱっている間。新しい大きさと角度を渡す</summary>
        public event Action<float, float> Resized;
        public event Action RemoveClicked;

        void Awake()
        {
            handle.Pressed += OnPressed;
            handle.Dragged += OnDragged;
            removeButton.onClick.AddListener(() => RemoveClicked?.Invoke());
        }

        /// <param name="selected">選んでいるスタンプ。なければ null で、枠を隠す</param>
        public void Show(DecoMark selected, Texture texture)
        {
            mark = selected;
            gameObject.SetActive(selected != null && texture != null);
            if (!gameObject.activeSelf) return;
            RectTransform rect = (RectTransform)transform;
            rect.anchoredPosition = canvas.ToLocal(selected.position);
            rect.localRotation = Quaternion.Euler(0f, 0f, selected.angle);
            // × の絵は、スタンプを回しても傾けない
            removeButton.transform.rotation = Quaternion.identity;
            rect.sizeDelta = DecoPainter.Fit(texture, selected.size) * canvas.Height + Vector2.one * margin * 2f;
        }

        void OnPressed(PointerEventData eventData)
        {
            Vector2 offset = Offset(eventData);
            startSize = mark.size;
            startAngle = mark.angle;
            startDistance = Mathf.Max(offset.magnitude, 1f);
            startDirection = Direction(offset);
            Grabbed?.Invoke();
        }

        void OnDragged(PointerEventData eventData)
        {
            if (mark == null) return;
            Vector2 offset = Offset(eventData);
            Resized?.Invoke(startSize * offset.magnitude / startDistance, startAngle + Direction(offset) - startDirection);
        }

        Vector2 Offset(PointerEventData eventData) => canvas.ScreenToLocal(eventData) - canvas.ToLocal(mark.position);

        static float Direction(Vector2 offset) => Mathf.Atan2(offset.y, offset.x) * Mathf.Rad2Deg;
    }
}
