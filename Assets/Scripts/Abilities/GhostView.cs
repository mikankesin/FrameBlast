using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Abilities
{
    /// <summary>
    /// 【見通しのレンズ】姿を消しているものの、うっすらした姿。「見通す」モードで構えている間だけ見える。
    /// 本当の体とは別の Renderer を使う。いつ姿を消すかは、付けた側（EnemyVeil・EyeVeil）が IsHidden で決める。
    /// </summary>
    public class GhostView : MonoBehaviour
    {
        static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        static readonly int EmissiveColorId = Shader.PropertyToID("_EmissiveColor");

        [SerializeField] CameraAbilityData requiredAbility;
        [Tooltip("うすい姿（ふだんは消しておく）")]
        [SerializeField] Renderer[] ghosts = new Renderer[0];
        [SerializeField] Color color = new Color(0.7f, 0.9f, 1f, 0.4f);
        [SerializeField, ColorUsage(false, true)] Color emission = new Color(0.5f, 1.2f, 1.6f);
        [SerializeField, Min(0.01f)] float fadeTime = 0.25f;

        MaterialPropertyBlock block;
        float seen;
        float drawn = -1f;

        /// <summary>姿を消しているか。その間だけ、構えると見える</summary>
        public bool IsHidden { get; set; }

        /// <summary>構えていなくても見せる濃さ（0〜1）。気配や、消える前の知らせに使う</summary>
        public float Hint { get; set; }

        /// <summary>この写真に写ったら、姿を現すか（「見通す」モードで撮ったか）</summary>
        public bool Develops(Photo photo) => photo.Carries(requiredAbility);

        void Awake()
        {
            block = new MaterialPropertyBlock();
            Draw(0f);
        }

        void OnDisable()
        {
            seen = 0f;
            Draw(0f);
        }

        void LateUpdate()
        {
            PhotoCamera camera = PhotoCamera.Current;
            bool isLooking = IsHidden && camera != null && camera.IsReady && PhotoModes.IsUsing(requiredAbility);
            // 姿を現したら、すぐに消す（写真に、本当の体だけが写るように）
            seen = IsHidden ? Mathf.MoveTowards(seen, isLooking ? 1f : 0f, Time.deltaTime / fadeTime) : 0f;
            Draw(Mathf.Max(seen, Hint));
        }

        void Draw(float level)
        {
            if (Mathf.Approximately(level, drawn)) return;
            drawn = level;
            Color tint = color;
            tint.a *= level;
            foreach (Renderer ghost in ghosts)
            {
                if (ghost == null) continue;
                ghost.enabled = level > 0.001f;
                if (!ghost.enabled) continue;
                ghost.GetPropertyBlock(block);
                block.SetColor(BaseColorId, tint);
                block.SetColor(EmissiveColorId, emission * level);
                ghost.SetPropertyBlock(block);
            }
        }
    }
}
