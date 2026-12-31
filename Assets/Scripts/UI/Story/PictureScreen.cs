using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>紙芝居（PictureStoryMovie）の画面。とばす案内などに加えて、ふちの付いた絵と、その下の 1 文を出す</summary>
    public class PictureScreen : MovieScreen
    {
        [Header("紙芝居")]
        [Tooltip("絵の後ろの、画面いっぱいの紙")]
        [SerializeField] GameObject ground;
        [Tooltip("ふちと絵")]
        [SerializeField] CanvasGroup frame;
        [Tooltip("今の絵と次の絵。同じ大きさで重ねておく")]
        [SerializeField] Image[] pictures = new Image[2];
        [SerializeField] CanvasGroup lineGroup;
        [SerializeField] TMP_Text line;

        [Header("動き")]
        [Tooltip("前の絵から次の絵へ替わる時間（秒）")]
        [SerializeField, Min(0.05f)] float changeTime = 1.2f;
        [Tooltip("見せている間に、ゆっくり大きくする量。1 なら動かない")]
        [SerializeField, Range(1f, 1.2f)] float zoom = 1.05f;
        [Tooltip("絵が出始めてから、言葉を出し始めるまでの時間（秒）")]
        [SerializeField, Min(0f)] float lineDelay = 0.8f;
        [SerializeField, Min(0.05f)] float lineFadeTime = 0.6f;

        int current = -1;

        public override void Clear()
        {
            base.Clear();
            frame.DOKill();
            lineGroup.DOKill();
            ground.SetActive(false);
            frame.alpha = 0f;
            lineGroup.alpha = 0f;
            current = -1;
        }

        /// <summary>絵を出す前の、紙だけの画面にする</summary>
        public void Prepare()
        {
            ground.SetActive(true);
            foreach (Image picture in pictures) picture.enabled = false;
        }

        /// <summary>次の絵と言葉を出す。time は、この絵を見せる長さ（秒）</summary>
        public void Show(Sprite sprite, string text, float time)
        {
            bool isFirst = current < 0;
            current = isFirst ? 0 : 1 - current;
            Image picture = pictures[current];
            picture.sprite = sprite;
            picture.enabled = true;
            picture.transform.SetAsLastSibling();

            Color color = Color.white;
            color.a = isFirst ? 1f : 0f;
            picture.color = color;
            if (isFirst) Fade(frame, 1f, changeTime);
            else picture.DOFade(1f, changeTime).SetId(this).SetLink(gameObject);

            // 次の絵に替わっている間も、動きを止めない
            picture.rectTransform.localScale = Vector3.one;
            picture.rectTransform.DOScale(zoom, time + changeTime).SetEase(Ease.Linear).SetId(this).SetLink(gameObject);

            Sequence words = DOTween.Sequence().SetId(this).SetLink(gameObject);
            if (!isFirst) words.Append(lineGroup.DOFade(0f, lineFadeTime * 0.5f));
            words.AppendInterval(lineDelay);
            words.AppendCallback(() => line.text = text);
            words.Append(lineGroup.DOFade(1f, lineFadeTime));
        }
    }
}
