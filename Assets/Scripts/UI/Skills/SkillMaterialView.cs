using System;
using FrameBlast.Photography;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>合成の材料 1 枚の枠。押すと、選んだ写真を手札に戻す</summary>
    public class SkillMaterialView : MonoBehaviour
    {
        [SerializeField] Button button;
        [Tooltip("写真を選んだときだけ出すもの")]
        [SerializeField] GameObject filled;
        [Tooltip("写真を選んでいないときだけ出すもの")]
        [SerializeField] GameObject empty;
        [SerializeField] RawImage picture;
        [Tooltip("写真の名前と写り")]
        [SerializeField] TMP_Text nameLabel;

        public event Action Clicked;

        public GameObject SelectObject => button.gameObject;

        void Awake()
        {
            button.onClick.AddListener(() => Clicked?.Invoke());
        }

        public void Bind(Photo photo)
        {
            filled.SetActive(photo != null);
            empty.SetActive(photo == null);
            nameLabel.text = photo != null ? $"{photo.Subject.DisplayName}<size=75%>　写り {photo.Quality * 100f:0}%</size>" : "";
            if (photo != null) PhotoPictureFitter.Show(picture, photo.Image);
        }
    }
}
