using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>設定の値を表すバー。マウスで押したり、引っぱったりして変えられる</summary>
    public class SettingBar : MonoBehaviour, IPointerDownHandler, IDragHandler
    {
        [SerializeField] Image fill;
        [SerializeField] RectTransform knob;

        /// <summary>マウスで動かしたとき。0〜1 の位置を渡す</summary>
        public event Action<float> Moved;

        public void Show(float amount)
        {
            fill.fillAmount = amount;
            knob.anchorMin = knob.anchorMax = new Vector2(amount, 0.5f);
        }

        public void OnPointerDown(PointerEventData eventData) => Move(eventData);
        public void OnDrag(PointerEventData eventData) => Move(eventData);

        void Move(PointerEventData eventData)
        {
            RectTransform rect = (RectTransform)transform;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, eventData.position, eventData.pressEventCamera, out Vector2 point)) return;
            Moved?.Invoke(Mathf.InverseLerp(rect.rect.xMin, rect.rect.xMax, point.x));
        }
    }
}
