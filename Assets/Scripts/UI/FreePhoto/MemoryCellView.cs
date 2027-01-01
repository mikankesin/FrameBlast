using System;
using FrameBlast.Photography;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>思い出の一覧の、写真 1 枚。選ぶと、大きく出る</summary>
    [RequireComponent(typeof(Button))]
    public class MemoryCellView : MonoBehaviour, ISelectHandler, IPointerEnterHandler
    {
        [SerializeField] RawImage picture;
        [Tooltip("大きく出している写真に付ける縁")]
        [SerializeField] GameObject selectedOutline;

        public event Action<MemoryCellView> Focused;

        public PhotoPicture Picture { get; private set; }

        public void Show(PhotoPicture shown)
        {
            Picture = shown;
            PhotoPictureFitter.Show(picture, shown.Image);
        }

        public void SetSelected(bool selected) => selectedOutline.SetActive(selected);

        public void Select() => GetComponent<Button>().Select();

        public void OnSelect(BaseEventData eventData) => Focused?.Invoke(this);

        public void OnPointerEnter(PointerEventData eventData) => Select();
    }
}
