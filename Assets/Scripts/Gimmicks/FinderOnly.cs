using FrameBlast.Abilities;
using FrameBlast.Audio;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Gimmicks
{
    /// <summary>
    /// 【7. 写真にだけ写る】ふだんは見えず、カメラを構えている間だけ見えるもの（見えない足場・足あと）。
    /// 撮ると「現像」されて、構えていなくても、しばらく見える。見えていないときも、足場には乗れる。
    /// 必要な能力のモードにしていなければ、構えても見えない。主役でなくても、写っていれば現像される。
    /// </summary>
    [RequireComponent(typeof(PhotoSubject))]
    public class FinderOnly : MonoBehaviour
    {
        static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        static readonly int EmissiveColorId = Shader.PropertyToID("_EmissiveColor");

        [Tooltip("必要な能力。空なら、いつでも見える")]
        [SerializeField] CameraAbilityData requiredAbility;
        [SerializeField] Renderer[] renderers = new Renderer[0];
        [Tooltip("撮ったあと、見えている時間（秒）。写りの悪い写真のときと、良い写真のとき")]
        [SerializeField] Vector2 developedTimeRange = new Vector2(8f, 16f);
        [Tooltip("消える前に、点滅して知らせる時間（秒）")]
        [SerializeField, Min(0f)] float warningTime = 2f;
        [SerializeField, Min(0.01f)] float fadeTime = 0.3f;

        [Header("見え方")]
        [SerializeField] Color color = new Color(0.7f, 0.9f, 1f, 0.35f);
        [SerializeField, ColorUsage(false, true)] Color emission = new Color(0.25f, 0.6f, 0.8f);
        [Tooltip("現像されているときの濃さ（構えている間に比べて何倍か）")]
        [SerializeField, Min(1f)] float developedBoost = 1.8f;
        [SerializeField] SoundData developSound;

        MaterialPropertyBlock block;
        PhotoSubject subject;
        float developedUntil;
        float shown;
        float boost = 1f;

        /// <summary>撮られて、構えていなくても見えているか</summary>
        public bool IsDeveloped => Time.time < developedUntil;

        void Awake()
        {
            block = new MaterialPropertyBlock();
            subject = GetComponent<PhotoSubject>();
            Show(0f);
        }

        void OnEnable() => subject.Exposed += OnExposed;

        void OnDisable() => subject.Exposed -= OnExposed;

        void OnExposed(Photo photo)
        {
            if (!photo.Carries(requiredAbility)) return;
            developedUntil = Mathf.Max(developedUntil, Time.time + photo.AbilityTime(developedTimeRange));
            SoundPlayer.PlayAt(developSound, transform.position);
        }

        void Update()
        {
            bool isLooking = PhotoCamera.Current != null && PhotoCamera.Current.IsReady && PhotoModes.IsUsing(requiredAbility);
            shown = Mathf.MoveTowards(shown, isLooking || IsDeveloped ? 1f : 0f, Time.deltaTime / fadeTime);
            boost = Mathf.MoveTowards(boost, IsDeveloped ? developedBoost : 1f, Time.deltaTime / fadeTime);

            float level = shown * boost;
            float left = developedUntil - Time.time;
            if (!isLooking && left > 0f && left < warningTime) level *= 0.4f + 0.6f * Mathf.PingPong(Time.time * 4f, 1f);
            Show(level);
        }

        void Show(float level)
        {
            Color tint = color;
            tint.a = Mathf.Clamp01(color.a * level);
            foreach (Renderer r in renderers)
            {
                if (r == null) continue;
                r.enabled = level > 0.001f;
                if (!r.enabled) continue;
                r.GetPropertyBlock(block);
                block.SetColor(BaseColorId, tint);
                block.SetColor(EmissiveColorId, emission * level);
                r.SetPropertyBlock(block);
            }
        }
    }
}
