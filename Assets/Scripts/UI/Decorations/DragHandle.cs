using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace FrameBlast.UI
{
    /// <summary>つまんで引っぱるところ。押したとき・引っぱっている間を知らせる</summary>
    public class DragHandle : MonoBehaviour, IInitializePotentialDragHandler, IPointerDownHandler, IDragHandler
    {
        public event Action<PointerEventData> Pressed;
        public event Action<PointerEventData> Dragged;

        public void OnInitializePotentialDrag(PointerEventData eventData) => eventData.useDragThreshold = false;
        public void OnPointerDown(PointerEventData eventData) => Pressed?.Invoke(eventData);
        public void OnDrag(PointerEventData eventData) => Dragged?.Invoke(eventData);
    }
}
