using DG.Tweening;
using FrameBlast.Bosses;
using TMPro;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>【思い出の守り人】が今まとっている思い出と、その割り方を、体力の下に出す</summary>
    public class FrameSealView : MonoBehaviour
    {
        [SerializeField] CanvasGroup group;
        [SerializeField] TMP_Text titleLabel;
        [SerializeField] TMP_Text hintLabel;
        [Tooltip("思い出ごとの言葉")]
        [SerializeField] FrameSealText[] texts = new FrameSealText[0];
        [SerializeField, Min(0.01f)] float fadeTime = 0.35f;

        void Awake() => group.alpha = 0f;

        void OnEnable()
        {
            FrameArmor.SealChanged += OnSealChanged;
            BossEncounter.Ended += OnEnded;
        }

        void OnDisable()
        {
            FrameArmor.SealChanged -= OnSealChanged;
            BossEncounter.Ended -= OnEnded;
            group.DOKill();
        }

        void OnSealChanged(FrameSeal seal)
        {
            FrameSealText text = System.Array.Find(texts, t => t.Seal == seal);
            group.DOKill();
            if (text != null)
            {
                titleLabel.text = text.Title;
                hintLabel.text = text.Hint;
            }
            group.DOFade(text != null ? 1f : 0f, fadeTime);
        }

        void OnEnded(BossEncounter encounter)
        {
            group.DOKill();
            group.DOFade(0f, fadeTime);
        }
    }
}
