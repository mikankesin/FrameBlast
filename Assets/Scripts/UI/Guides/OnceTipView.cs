using DG.Tweening;
using FrameBlast.Guides;
using TMPro;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>1 度だけ出す、1 行の案内（OnceTips）を、画面の下のほうに出す</summary>
    public class OnceTipView : MonoBehaviour
    {
        [SerializeField] OnceTips tips;
        [SerializeField] CanvasGroup group;
        [SerializeField] TMP_Text label;
        [Tooltip("出しておく時間（秒）")]
        [SerializeField, Min(0.1f)] float showTime = 5f;
        [SerializeField, Min(0.01f)] float fadeTime = 0.25f;

        void Awake() => group.alpha = 0f;

        void OnEnable() => tips.Shown += Show;

        void OnDisable() => tips.Shown -= Show;

        void Show(string text)
        {
            label.text = text;
            group.DOKill();
            DOTween.Sequence().SetTarget(group).SetLink(gameObject)
                .Append(group.DOFade(1f, fadeTime))
                .AppendInterval(showTime)
                .Append(group.DOFade(0f, fadeTime));
        }
    }
}
