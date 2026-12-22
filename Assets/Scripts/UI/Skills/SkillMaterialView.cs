using System;
using FrameBlast.Photography;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>合成の材料 1 つの枠（今のスキルか、合成する写真）。写真の枠を押すと、手札に戻す</summary>
    public class SkillMaterialView : MonoBehaviour
    {
        [Tooltip("押せない枠なら、空のまま")]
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
            if (button != null) button.onClick.AddListener(() => Clicked?.Invoke());
        }

        public void Bind(Photo photo) =>
            Bind(photo, photo != null ? $"{photo.Subject.DisplayName}<size=75%>　写り {photo.Quality * 100f:0}%</size>" : "");

        public void Bind(Photo photo, string label)
        {
            filled.SetActive(photo != null);
            empty.SetActive(photo == null);
            nameLabel.text = label;
            if (photo != null) PhotoPictureFitter.Show(picture, photo.Image);
        }
    }
}
