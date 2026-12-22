using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace FrameBlast.UI
{
    /// <summary>マウスを乗せた・ゲームパッドで選んだことを知らせる（付け替える前の比較の表示に使う）</summary>
    public class FocusNotifier : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
    {
        public event Action Focused;
        public event Action Unfocused;

        public void OnPointerEnter(PointerEventData eventData) => Focused?.Invoke();
        public void OnPointerExit(PointerEventData eventData) => Unfocused?.Invoke();
        public void OnSelect(BaseEventData eventData) => Focused?.Invoke();
        public void OnDeselect(BaseEventData eventData) => Unfocused?.Invoke();
    }
}
