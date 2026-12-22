using FrameBlast.Items;
using TMPro;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>遊んでいる間のコインの表示。増えたときだけ出て、続けて増えた分は「+」にまとめる</summary>
    public class MoneyHudView : MonoBehaviour
    {
        [SerializeField] PlayerWallet wallet;
        [SerializeField] CanvasGroup group;
        [SerializeField] TMP_Text totalLabel;
        [SerializeField] TMP_Text gainLabel;
        [Tooltip("最後に増えてから、消え始めるまでの時間（秒）")]
        [SerializeField, Min(0f)] float showTime = 2.5f;
        [Tooltip("出る・消えるのにかかる時間（秒）")]
        [SerializeField, Min(0.01f)] float fadeTime = 0.25f;

        int gain;
        float hideTime;

        void OnEnable()
        {
            wallet.Changed += OnChanged;
            group.alpha = 0f;
            gain = 0;
        }

        void OnDisable()
        {
            wallet.Changed -= OnChanged;
        }

        void OnChanged(int change)
        {
            // 使ったときは、メニューの中で見えているので出さない
            if (change <= 0) return;
            gain += change;
            hideTime = Time.time + showTime;
            totalLabel.text = wallet.Money.ToString("N0");
            gainLabel.text = $"+{gain:N0}";
        }

        void Update()
        {
            bool visible = gain > 0 && Time.time < hideTime;
            group.alpha = Mathf.MoveTowards(group.alpha, visible ? 1f : 0f, Time.deltaTime / fadeTime);
            if (!visible && group.alpha <= 0f) gain = 0;
        }
    }
}
