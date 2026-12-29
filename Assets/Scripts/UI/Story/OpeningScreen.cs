using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>
    /// 始まりの場面（OpeningMovie）の画面。まぶた・言葉・拾うボタンの案内・のぞいた枠・撮った写真を出す。
    /// 始まったときは、目を閉じている（真っ暗）。
    /// </summary>
    public class OpeningScreen : MonoBehaviour
    {
        static readonly int openId = Shader.PropertyToID("_Open");

        [Header("まぶた")]
        [Tooltip("FrameBlast/UI/Eyelids のマテリアルを付けた、画面いっぱいの画像")]
        [SerializeField] Image eyelids;
        [Tooltip("まばたきするとき、最初に少しだけ開く大きさ")]
        [SerializeField, Range(0f, 1f)] float firstOpen = 0.3f;
        [Tooltip("目を全部開けるのにかける時間（秒）")]
        [SerializeField, Min(0.1f)] float openTime = 1.8f;
        [Tooltip("画面全体を暗くする、黒い画像")]
        [SerializeField] CanvasGroup dark;

        [Header("言葉")]
        [SerializeField] TMP_Text lineLabel;
        [SerializeField] CanvasGroup line;
        [SerializeField, Min(0.05f)] float lineFadeTime = 0.5f;

        [Header("案内")]
        [SerializeField] CanvasGroup prompt;
        [SerializeField] TMP_Text promptKey;
        [SerializeField] CanvasGroup skip;
        [Tooltip("カメラをのぞいている間の枠")]
        [SerializeField] GameObject finder;

        [Header("写真")]
        [Tooltip("白いふちの写真。画面の真ん中に置く")]
        [SerializeField] RectTransform photo;
        [SerializeField] CanvasGroup photoGroup;
        [SerializeField] RawImage picture;
        [Tooltip("シャッターで暗くなってから、明るく戻るまでの時間（秒）")]
        [SerializeField, Min(0.01f)] float shutterTime = 0.18f;
        [Tooltip("小さくなったあとの大きさ")]
        [SerializeField, Range(0.05f, 1f)] float smallScale = 0.42f;
        [SerializeField, Range(-20f, 20f)] float smallTilt = -4f;
        [SerializeField, Min(0.05f)] float shrinkTime = 0.9f;
        [Tooltip("小さくなった写真を見せておく時間（秒）")]
        [SerializeField, Min(0f)] float photoHoldTime = 0.9f;
        [SerializeField, Min(0.05f)] float putAwayTime = 0.6f;

        Material lids;

        void Awake()
        {
            // 元のマテリアルを書き換えないように、写しを使う
            lids = new Material(eyelids.material);
            eyelids.material = lids;
            Clear();
            eyelids.enabled = true;
            SetOpen(0f);
            dark.alpha = 0f;
        }

        void OnDestroy() => Destroy(lids);

        /// <summary>まぶたと黒い画像のほかを、全部片付ける</summary>
        public void Clear()
        {
            DOTween.Kill(this);
            eyelids.enabled = false;
            line.alpha = prompt.alpha = skip.alpha = 0f;
            finder.SetActive(false);
            photo.gameObject.SetActive(false);
        }

        /// <summary>1 度まばたきしてから、目を開ける</summary>
        public IEnumerator WakeUp()
        {
            Sequence blink = DOTween.Sequence().SetId(this).SetLink(gameObject);
            blink.Append(Lids(firstOpen, 0.9f, Ease.OutSine));
            blink.AppendInterval(0.35f);
            blink.Append(Lids(0f, 0.35f, Ease.InSine));
            blink.AppendInterval(0.45f);
            blink.Append(Lids(1f, openTime, Ease.InOutSine));
            yield return blink.WaitForCompletion();
            eyelids.enabled = false;
        }

        public void ShowLine(string text)
        {
            lineLabel.text = text;
            Fade(line, 1f, lineFadeTime);
        }

        public void HideLine() => Fade(line, 0f, lineFadeTime);

        public void ShowPrompt(string key)
        {
            promptKey.text = key;
            Fade(prompt, 1f, 0.3f);
        }

        public void HidePrompt() => Fade(prompt, 0f, 0.15f);

        public void ShowSkip() => Fade(skip, 1f, 0.8f);

        public void ShowFinder(bool show) => finder.SetActive(show);

        public IEnumerator Darken(float time)
        {
            yield return Fade(dark, 1f, time).WaitForCompletion();
        }

        public IEnumerator Lighten(float time)
        {
            yield return Fade(dark, 0f, time).WaitForCompletion();
        }

        /// <summary>シャッターが閉じて開くように一瞬だけ暗くして、撮った写真を画面いっぱいに出す。白いふちは、画面の外に隠れている</summary>
        public void ShowPhoto(Texture image)
        {
            Fade(skip, 0f, 0.1f);
            photo.gameObject.SetActive(true);
            photo.localScale = Vector3.one;
            photo.localRotation = Quaternion.identity;
            photo.anchoredPosition = Vector2.zero;
            photoGroup.alpha = 1f;
            PhotoPictureFitter.Show(picture, image);
            dark.alpha = 1f;
            Fade(dark, 0f, shutterTime);
        }

        /// <summary>写真を小さくして、裏のゲームの画面を見せる</summary>
        public IEnumerator ShrinkPhoto()
        {
            yield return DOTween.Sequence().SetId(this).SetLink(gameObject)
                .Join(photo.DOScale(smallScale, shrinkTime).SetEase(Ease.InOutCubic))
                .Join(photo.DOLocalRotate(new Vector3(0f, 0f, smallTilt), shrinkTime).SetEase(Ease.InOutCubic))
                .WaitForCompletion();
        }

        public IEnumerator PutAwayPhoto()
        {
            yield return DOTween.Sequence().SetId(this).SetLink(gameObject)
                .AppendInterval(photoHoldTime)
                .Append(photo.DOAnchorPosY(-420f, putAwayTime).SetEase(Ease.InCubic))
                .Join(photo.DOScale(smallScale * 0.5f, putAwayTime).SetEase(Ease.InCubic))
                .Join(photoGroup.DOFade(0f, putAwayTime).SetEase(Ease.InCubic))
                .WaitForCompletion();
        }

        Tween Lids(float open, float time, Ease ease) => DOTween.To(() => lids.GetFloat(openId), SetOpen, open, time).SetEase(ease);

        void SetOpen(float open) => lids.SetFloat(openId, open);

        Tween Fade(CanvasGroup group, float alpha, float time)
        {
            group.DOKill();
            return group.DOFade(alpha, time).SetLink(gameObject);
        }
    }
}
