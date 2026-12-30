using DG.Tweening;
using FrameBlast.Gimmicks;
using FrameBlast.Photography;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>手札の写真 1 枚の表示。撮った絵だけを出し、名前や属性などの情報は出さない。技の写真だけは、枠の色を変える。まとめて撃つ印が付いていれば、撃つ順の番号を出す</summary>
    public class PhotoCardView : MonoBehaviour
    {
        [Tooltip("中身。揺らしたり持ち上げたりするとき、これだけを動かす（並びはそのまま）")]
        [SerializeField] RectTransform body;
        [Tooltip("狙っている仕掛けに合うとき、持ち上がる高さ")]
        [SerializeField, Min(0f)] float liftHeight = 26f;
        [Tooltip("使える場所が近くにあるときの、揺れの大きさ（度）")]
        [SerializeField, Min(0f)] float shakeAngle = 7f;
        [Tooltip("撮った絵")]
        [SerializeField] RawImage picture;
        [Tooltip("選んでいるときだけ表示する枠")]
        [SerializeField] GameObject selectedFrame;
        [Tooltip("選んでいるときの大きさ")]
        [SerializeField, Min(1f)] float selectedScale = 1.1f;
        [Tooltip("技の写真のときだけ表示する枠")]
        [SerializeField] GameObject techniqueFrame;
        [Tooltip("まとめて撃つ印が付いているときだけ表示する目印")]
        [SerializeField] GameObject markBadge;
        [Tooltip("印の目印に出す、撃つ順の番号")]
        [SerializeField] TMP_Text markNumber;
        [Tooltip("カード全体の濃さ（チェキが飛んでくる間、見えなくするのに使う）")]
        [SerializeField] CanvasGroup group;
        [Tooltip("手札に入ったときに、はねる大きさ")]
        [SerializeField, Range(0f, 0.5f)] float punchSize = 0.14f;
        [SerializeField, Min(0.01f)] float punchTime = 0.22f;

        Tween punch;
        float lift;

        /// <summary>カードの幅を変える（高さも同じ比率で変わる）。枚数が多いときに、小さくして並べる</summary>
        public void SetWidth(float width)
        {
            RectTransform rect = (RectTransform)transform;
            Vector2 size = rect.sizeDelta;
            if (Mathf.Approximately(size.x, width)) return;
            rect.sizeDelta = new Vector2(width, size.y * width / size.x);
        }

        /// <param name="markOrder">印を付けた順番（0 から）。付いていなければ -1</param>
        public void Bind(Photo photo, bool selected, int markOrder)
        {
            PhotoPictureFitter.Show(picture, photo.Image);
            techniqueFrame.SetActive(photo.IsTechnique);
            if (selectedFrame != null) selectedFrame.SetActive(selected);
            if (markBadge != null) markBadge.SetActive(markOrder >= 0);
            if (markNumber != null && markOrder >= 0) markNumber.text = (markOrder + 1).ToString();
            punch?.Kill();
            transform.localScale = Vector3.one * (selected ? selectedScale : 1f);
        }

        public void SetVisible(bool visible)
        {
            group.alpha = visible ? 1f : 0f;
        }

        /// <summary>使える場所を教える動き。isCalling なら、的の輪と同じ拍子で揺れる。fitsAim なら、持ち上がる</summary>
        public void Answer(bool isCalling, bool fitsAim)
        {
            float beat = isCalling ? PhotoBeat.Strength : 0f;
            float goal = fitsAim ? liftHeight : 0f;
            lift = Mathf.Lerp(lift, goal, 1f - Mathf.Exp(-14f * Time.unscaledDeltaTime));
            body.anchoredPosition = new Vector2(0f, lift + beat * liftHeight * 0.5f);
            body.localRotation = Quaternion.Euler(0f, 0f, isCalling ? PhotoBeat.Shake * shakeAngle : 0f);
        }

        /// <summary>軽くはねさせる（手札に入った手ごたえ）</summary>
        public void Punch()
        {
            punch?.Complete();
            punch = transform.DOPunchScale(Vector3.one * punchSize, punchTime, 6, 0.6f).SetUpdate(true).SetLink(gameObject);
        }
    }
}
