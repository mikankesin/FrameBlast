using System;
using FrameBlast.Photography;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>装備画面に並ぶ、手札の写真 1 枚。押すと装備する</summary>
    public class EquipHandPhotoView : MonoBehaviour
    {
        [SerializeField] Button button;
        [SerializeField] FocusNotifier focus;
        [SerializeField] RawImage picture;
        [Tooltip("装備できない写真（攻撃・環境）を薄くするための CanvasGroup")]
        [SerializeField] CanvasGroup group;
        [Tooltip("装備できない写真の濃さ")]
        [SerializeField, Range(0f, 1f)] float unusableAlpha = 0.3f;

        public event Action<Photo> Clicked;
        public event Action<Photo> Focused;
        public event Action Unfocused;

        public Photo Photo { get; private set; }

        void Awake()
        {
            button.onClick.AddListener(() => Clicked?.Invoke(Photo));
            focus.Focused += () => Focused?.Invoke(Photo);
            focus.Unfocused += () => Unfocused?.Invoke();
        }

        public void Bind(Photo photo, bool usable)
        {
            Photo = photo;
            group.alpha = usable ? 1f : unusableAlpha;
            PhotoPictureFitter.Show(picture, photo.Image);
        }
    }
}
