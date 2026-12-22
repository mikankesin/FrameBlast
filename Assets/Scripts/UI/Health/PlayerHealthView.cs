using FrameBlast.Combat;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>プレイヤーの体力のバー。減った分は少しの間だけ白く残り、少なくなると赤く点滅する</summary>
    public class PlayerHealthView : MonoBehaviour
    {
        [SerializeField] Health health;
        [Tooltip("残りの体力。右端のアンカーを動かして長さを変える")]
        [SerializeField] RectTransform fill;
        [Tooltip("減った分。fill の後ろに置く")]
        [SerializeField] RectTransform trail;
        [SerializeField] Image fillImage;
        [SerializeField] TMP_Text label;

        [Header("動き")]
        [Tooltip("減ってから、白い部分が縮み始めるまでの時間（秒）")]
        [SerializeField, Min(0f)] float trailDelay = 0.4f;
        [Tooltip("白い部分が縮む速さと、回復したときに伸びる速さ（1 秒に、バー全体の何倍か）")]
        [SerializeField, Min(0.01f)] float barSpeed = 0.9f;

        [Header("少ないとき")]
        [Tooltip("残りがこの割合を下回ったら、赤くする")]
        [SerializeField, Range(0f, 1f)] float lowRatio = 0.3f;
        [SerializeField] Color normalColor = new Color(0.62f, 0.83f, 0.45f);
        [SerializeField] Color lowColor = new Color(0.94f, 0.4f, 0.31f);
        [SerializeField] Color lowPulseColor = new Color(1f, 0.68f, 0.56f);
        [Tooltip("点滅の速さ（1 秒の回数）")]
        [SerializeField, Min(0f)] float pulseSpeed = 1.4f;

        float shown;
        float trailing;
        float trailWait;
        int shownValue = -1;

        void Start()
        {
            // セーブの続きは、ほかの Start より先に読み終わっている
            shown = trailing = health.Ratio;
        }

        void LateUpdate()
        {
            Animate(health.Ratio);
            fill.anchorMax = new Vector2(shown, 1f);
            trail.anchorMax = new Vector2(trailing, 1f);
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * pulseSpeed * 2f * Mathf.PI);
            fillImage.color = health.Ratio < lowRatio ? Color.Lerp(lowColor, lowPulseColor, pulse) : normalColor;
            ShowValue();
        }

        void Animate(float ratio)
        {
            float step = barSpeed * Time.deltaTime;
            if (ratio < shown)
            {
                shown = ratio;
                trailWait = trailDelay;
            }
            else
            {
                shown = Mathf.MoveTowards(shown, ratio, step);
            }

            trailWait -= Time.deltaTime;
            if (trailWait <= 0f) trailing = Mathf.MoveTowards(trailing, shown, step);
            trailing = Mathf.Max(trailing, shown);
        }

        void ShowValue()
        {
            // 少しでも残っていれば 0 とは出さない
            int value = Mathf.CeilToInt(health.Current);
            if (value == shownValue) return;
            shownValue = value;
            label.text = $"{value}<size=72%><color=#B9B2A6> / {health.Max:0}</color></size>";
        }
    }
}
