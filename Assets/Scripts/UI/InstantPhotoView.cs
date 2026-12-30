using FrameBlast.Photography;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>撮った直後に出てくる、白いふちのチェキ。動かすのは ShutterFeedbackView</summary>
    public class InstantPhotoView : MonoBehaviour
    {
        [SerializeField] RawImage picture;
        [SerializeField] Image paper;
        [SerializeField] TMP_Text qualityLabel;
        [Tooltip("よく写ったときだけ出す、まわりの光")]
        [SerializeField] GameObject glow;
        [SerializeField] Color paperColor = new Color(0.98f, 0.97f, 0.94f);
        [Tooltip("よく写ったときのふちの色")]
        [SerializeField] Color goldColor = new Color(1f, 0.84f, 0.42f);
        [Tooltip("ふちを金色にする、写りの良さ")]
        [SerializeField, Range(0f, 1f)] float goldQuality = 0.85f;
        [Tooltip("技の写真のふちの色")]
        [SerializeField] Color techniqueColor = new Color(1f, 0.5f, 0.16f);

        public RectTransform Rect => (RectTransform)transform;

        public void Show(Photo photo)
        {
            gameObject.SetActive(true);
            PhotoPictureFitter.Show(picture, photo.Image);
            bool gold = photo.IsTechnique || photo.Quality >= goldQuality;
            paper.color = photo.IsTechnique ? techniqueColor : gold ? goldColor : paperColor;
            glow.SetActive(gold);
            qualityLabel.text = photo.IsTechnique ? $"技の写真 {photo.Quality * 100f:0}%" : $"写り {photo.Quality * 100f:0}%";
        }

        public void Hide()
        {
            picture.texture = null;
            gameObject.SetActive(false);
        }
    }
}
