using UnityEngine;

namespace FrameBlast.Gimmicks
{
    /// <summary>
    /// 仕掛けの光るところ（模様・石など）。文字を使わずに、今の様子を光で伝える。
    /// ・ふだんは弱く光り、入ると強く光る
    /// ・切れる前は点滅する
    /// ・合わないものが当たると、一瞬だけ別の色になる
    /// 画面が光で埋まらないよう、光るのは renderers だけにする。
    /// </summary>
    public class GimmickGlow : MonoBehaviour
    {
        static readonly int EmissiveColorId = Shader.PropertyToID("_EmissiveColor");

        /// <summary>切れる前に点滅する時間（秒）</summary>
        const float WarningTime = 1.5f;
        const float WrongTime = 0.45f;

        [SerializeField] Renderer[] renderers = new Renderer[0];
        [Tooltip("ふだんの光")]
        [SerializeField, ColorUsage(false, true)] Color idleColor = new Color(0.12f, 0.16f, 0.2f);
        [Tooltip("入っているときの光")]
        [SerializeField, ColorUsage(false, true)] Color litColor = new Color(0.8f, 2.4f, 2.8f);
        [Tooltip("合わないものが当たったときの光")]
        [SerializeField, ColorUsage(false, true)] Color wrongColor = new Color(1.6f, 0.25f, 0.15f);
        [Tooltip("光が変わる速さ（1 秒あたり）")]
        [SerializeField, Min(0.1f)] float fadeSpeed = 6f;

        MaterialPropertyBlock block;
        float target;
        float level;
        float blinkUntil;
        float wrongUntil;
        bool isDormant;

        void Awake()
        {
            block = new MaterialPropertyBlock();
            Show(idleColor);
        }

        /// <summary>光の強さ（0〜1）</summary>
        public void SetLevel(float value)
        {
            target = Mathf.Clamp01(value);
            blinkUntil = 0f;
        }

        /// <summary>切れるまでの残り時間を伝える。少なくなると点滅する</summary>
        public void SetTimeLeft(float seconds)
        {
            if (seconds <= WarningTime) blinkUntil = Time.time + seconds;
        }

        /// <summary>眠らせる・起こす。眠っている間は光らず、まだ使えないことを伝える（必要な能力がないとき）</summary>
        public void SetDormant(bool dormant) => isDormant = dormant;

        public void FlashWrong() => wrongUntil = Time.time + WrongTime;

        void Update()
        {
            level = Mathf.MoveTowards(level, target, fadeSpeed * Time.deltaTime);
            float shown = level;
            if (Time.time < blinkUntil) shown *= 0.35f + 0.65f * Mathf.PingPong(Time.time * 5f, 1f);
            Color color = isDormant ? Color.black : Color.LerpUnclamped(idleColor, litColor, shown);
            if (Time.time < wrongUntil) color = Color.Lerp(color, wrongColor, (wrongUntil - Time.time) / WrongTime);
            Show(color);
        }

        void Show(Color color)
        {
            foreach (Renderer r in renderers)
            {
                if (r == null) continue;
                r.GetPropertyBlock(block);
                block.SetColor(EmissiveColorId, color);
                r.SetPropertyBlock(block);
            }
        }
    }
}
