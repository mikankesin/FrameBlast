using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>物語の場面（Movie）の画面。言葉・とばす案内・上下の黒い帯・画面全体の暗転を出す</summary>
    public class MovieScreen : MonoBehaviour
    {
        [Tooltip("画面全体を暗くする、黒い画像")]
        [SerializeField] CanvasGroup dark;

        [Header("言葉")]
        [SerializeField] TMP_Text lineLabel;
        [SerializeField] CanvasGroup line;
        [SerializeField, Min(0.05f)] float lineFadeTime = 0.5f;

        [Header("案内")]
        [SerializeField] CanvasGroup skip;

        [Header("上下の帯")]
        [Tooltip("場面の間だけ出す、上下の黒い帯。なければ空のまま")]
        [SerializeField] RectTransform topBar;
        [SerializeField] RectTransform bottomBar;
        [SerializeField, Min(0.05f)] float barTime = 0.8f;

        protected virtual void Awake()
        {
            Clear();
            dark.alpha = 0f;
        }

        /// <summary>黒い画像のほかを、全部片付ける</summary>
        public virtual void Clear()
        {
            DOTween.Kill(this);
            line.DOKill();
            skip.DOKill();
            line.alpha = skip.alpha = 0f;
            SetBars(0f);
        }

        /// <summary>すぐに真っ暗にする</summary>
        public void SetDark()
        {
            dark.DOKill();
            dark.alpha = 1f;
        }

        public IEnumerator Darken(float time)
        {
            yield return Fade(dark, 1f, time).WaitForCompletion();
        }

        public IEnumerator Lighten(float time)
        {
            yield return Fade(dark, 0f, time).WaitForCompletion();
        }

        public void ShowLine(string text)
        {
            lineLabel.text = text;
            Fade(line, 1f, lineFadeTime);
        }

        public void HideLine() => Fade(line, 0f, lineFadeTime);

        public void ShowSkip() => Fade(skip, 1f, 0.8f);

        public void HideSkip() => Fade(skip, 0f, 0.1f);

        /// <summary>上下の帯を、画面の外から出す</summary>
        public void ShowBars()
        {
            if (topBar != null) DOVirtual.Float(0f, 1f, barTime, SetBars).SetEase(Ease.InOutSine).SetId(this).SetLink(gameObject);
        }

        void SetBars(float shown)
        {
            if (topBar == null) return;
            topBar.anchoredPosition = new Vector2(0f, topBar.rect.height * (1f - shown));
            bottomBar.anchoredPosition = new Vector2(0f, -bottomBar.rect.height * (1f - shown));
        }

        protected Tween Fade(CanvasGroup group, float alpha, float time)
        {
            group.DOKill();
            return group.DOFade(alpha, time).SetLink(gameObject);
        }
    }
}
