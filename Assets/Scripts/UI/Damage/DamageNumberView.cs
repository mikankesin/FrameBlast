using DG.Tweening;
using FrameBlast.Combat;
using TMPro;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>
    /// ダメージの数字 1 つ。1 文字ずつ跳ねて出て、少し止まってから、上に抜けて消える。
    /// 出た場所はワールドに固定する（カメラを動かしても、当てた場所に残る）。
    /// </summary>
    public class DamageNumberView : MonoBehaviour
    {
        [SerializeField] TMP_Text label;
        [SerializeField] CanvasGroup group;
        [Tooltip("上に抜けるときに動かすもの（label の親）")]
        [SerializeField] RectTransform body;

        [Header("出る")]
        [Tooltip("1 文字が大きくなって出る時間（秒）")]
        [SerializeField, Min(0.01f)] float popTime = 0.16f;
        [Tooltip("次の文字が出るまでの間（秒）")]
        [SerializeField, Min(0f)] float stagger = 0.045f;
        [Tooltip("跳ねる高さ（1920×1080 の画面で）")]
        [SerializeField, Min(0f)] float hopHeight = 26f;
        [Tooltip("跳ねて落ちるまでの時間（秒）")]
        [SerializeField, Min(0.01f)] float hopTime = 0.3f;

        [Header("消える")]
        [Tooltip("出てから、消え始めるまでの時間（秒）")]
        [SerializeField, Min(0f)] float holdTime = 0.65f;
        [SerializeField, Min(0.01f)] float fadeTime = 0.25f;
        [Tooltip("消えるときに上がる高さ（1920×1080 の画面で）")]
        [SerializeField, Min(0f)] float riseHeight = 30f;

        DOTweenTMPAnimator characters;
        Sequence sequence;
        Vector3 worldPoint;
        Vector2 offset;
        float size;
        float alpha;

        public bool IsFinished { get; private set; } = true;
        /// <summary>どの敵のダメージか（同じ敵の数字どうしが重ならないようにするのに使う）</summary>
        public CombatTarget Target { get; set; }
        /// <summary>ずらす場所の番号</summary>
        public int Slot { get; set; }

        /// <summary>point（ワールド座標）から offset（画面）だけずらしたところに出す。hops は、1 文字ずつ跳ねるか</summary>
        public void Play(Vector3 point, Vector2 offset, int amount, Color color, float size, bool hops)
        {
            Stop();
            worldPoint = point;
            this.offset = offset;
            this.size = size;
            alpha = 1f;
            IsFinished = false;
            body.anchoredPosition = Vector2.zero;
            transform.SetAsLastSibling();
            gameObject.SetActive(true);

            label.color = color;
            label.SetText("{0}", amount);
            // 文字を変えたあとに作り直さないと、前の数字の形で動いてしまう
            if (characters == null) characters = new DOTweenTMPAnimator(label);
            else characters.Refresh();

            sequence = DOTween.Sequence().SetLink(gameObject);
            for (int i = 0; i < characters.textInfo.characterCount; i++)
            {
                float start = hops ? i * stagger : 0f;
                characters.SetCharScale(i, Vector3.zero);
                sequence.Insert(start, characters.DOScaleChar(i, 1f, popTime).SetEase(hops ? Ease.OutBack : Ease.OutQuad));
                if (!hops) continue;
                sequence.Insert(start, characters.DOOffsetChar(i, new Vector3(0f, hopHeight, 0f), hopTime * 0.4f).SetEase(Ease.OutQuad));
                sequence.Insert(start + hopTime * 0.4f, characters.DOOffsetChar(i, Vector3.zero, hopTime * 0.6f).SetEase(Ease.OutBounce));
            }
            sequence.Insert(holdTime, DOTween.To(() => alpha, a => alpha = a, 0f, fadeTime).SetEase(Ease.InQuad));
            sequence.Insert(holdTime, body.DOAnchorPosY(riseHeight, fadeTime).SetEase(Ease.InQuad));
            sequence.OnComplete(() => IsFinished = true);
        }

        /// <summary>カメラの動きに合わせて、画面の中の場所を直す。後ろに回ったら見えなくする</summary>
        public void Follow(Camera cam, float maxDistance, float farScale)
        {
            Vector3 screen = cam != null ? cam.WorldToScreenPoint(worldPoint) : Vector3.zero;
            bool visible = screen.z > 0f;
            group.alpha = visible ? alpha : 0f;
            if (!visible) return;

            float canvasScale = transform.parent.lossyScale.x;
            transform.position = new Vector3(screen.x + offset.x * canvasScale, screen.y + offset.y * canvasScale, 0f);
            transform.localScale = Vector3.one * (size * Mathf.Lerp(1f, farScale, screen.z / maxDistance));
        }

        /// <summary>途中でも片付ける</summary>
        public void Stop()
        {
            sequence?.Kill();
            sequence = null;
            IsFinished = true;
            gameObject.SetActive(false);
        }

        void OnDestroy()
        {
            // DOTween の一覧に残らないように外す
            if (characters != null) DOTweenTMPAnimator.DisposeInstanceFor(label);
        }
    }
}
