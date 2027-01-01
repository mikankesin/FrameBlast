using System;
using FrameBlast.Combat;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>反応の表の 1 マス。選ぶと、表の下に説明が出る</summary>
    [RequireComponent(typeof(Selectable), typeof(CanvasGroup))]
    public class ReactionNoteCell : MonoBehaviour, ISelectHandler, IDeselectHandler, IPointerEnterHandler
    {
        [SerializeField] TMP_Text label;
        [Tooltip("混ざって生まれる色を出すところ")]
        [SerializeField] Graphic color;
        [SerializeField] GameObject selectedOutline;

        ElementReaction reaction;

        public event Action<ElementReaction> Focused;

        /// <summary>null なら、選べない空のマスにする</summary>
        public void Show(ElementReaction shown)
        {
            reaction = shown;
            bool used = shown != null;
            GetComponent<CanvasGroup>().alpha = used ? 1f : 0f;
            GetComponent<CanvasGroup>().blocksRaycasts = used;
            GetComponent<Selectable>().interactable = used;
            selectedOutline.SetActive(false);
            if (!used) return;
            label.text = shown.DisplayName;
            color.color = shown.Color;
        }

        public void Select() => GetComponent<Selectable>().Select();

        public void OnSelect(BaseEventData eventData)
        {
            selectedOutline.SetActive(true);
            Focused?.Invoke(reaction);
        }

        public void OnDeselect(BaseEventData eventData) => selectedOutline.SetActive(false);

        public void OnPointerEnter(PointerEventData eventData) => Select();
    }
}
