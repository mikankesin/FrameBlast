using System;
using FrameBlast.Decorations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>デコしている写真を大きく出す場所。マウスの動きを、写真の中の場所（左下が 0、右上が 1）に直して知らせる</summary>
    public class DecoCanvas : MonoBehaviour, IInitializePotentialDragHandler, IPointerDownHandler, IDragHandler, IPointerUpHandler, IScrollHandler
    {
        [SerializeField] RawImage picture;

        public event Action<Vector2> Pressed;
        public event Action<Vector2> Dragged;
        public event Action Released;
        /// <summary>ホイールを回したとき。上なら正</summary>
        public event Action<float> Scrolled;

        RectTransform Area => (RectTransform)transform;
        /// <summary>写真の縦の長さ（この場所の単位）。スタンプの大きさは、これを 1 とする</summary>
        public float Height => Area.rect.height;

        public void Show(Texture image) => PhotoPictureFitter.Show(picture, image);

        /// <summary>写真の中の場所を、この場所の真ん中からの位置に直す</summary>
        public Vector2 ToLocal(Vector2 point) => Vector2.Scale(point - Vector2.one * 0.5f, Area.rect.size);

        /// <summary>画面の場所を、この場所の真ん中からの位置に直す</summary>
        public Vector2 ScreenToLocal(PointerEventData eventData)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(Area, eventData.position, eventData.pressEventCamera, out Vector2 local);
            return local - Area.rect.center;
        }

        /// <summary>local にスタンプ mark があるか</summary>
        public bool Hits(DecoMark mark, Texture texture, Vector2 local)
        {
            Vector2 offset = Quaternion.Euler(0f, 0f, -mark.angle) * (local - ToLocal(mark.position));
            Vector2 size = DecoPainter.Fit(texture, mark.size) * Height;
            return Mathf.Abs(offset.x) <= size.x * 0.5f && Mathf.Abs(offset.y) <= size.y * 0.5f;
        }

        // 少し動かしただけでも、すぐに線が引けるようにする
        public void OnInitializePotentialDrag(PointerEventData eventData) => eventData.useDragThreshold = false;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left) Pressed?.Invoke(ToPicture(eventData));
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left) Dragged?.Invoke(ToPicture(eventData));
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left) Released?.Invoke();
        }

        public void OnScroll(PointerEventData eventData) => Scrolled?.Invoke(eventData.scrollDelta.y);

        Vector2 ToPicture(PointerEventData eventData)
        {
            Vector2 local = ScreenToLocal(eventData), size = Area.rect.size;
            return new Vector2(local.x / size.x + 0.5f, local.y / size.y + 0.5f);
        }
    }
}
