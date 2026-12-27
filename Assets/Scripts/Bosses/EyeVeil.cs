using FrameBlast.Audio;
using FrameBlast.Effects;
using FrameBlast.Enemies;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Bosses
{
    /// <summary>
    /// 【見つめる瞳】姿を消す。消えている間は、カメラを構えたときだけ、うっすら見える。
    /// 写真に撮ると姿が現れて、しばらく動けなくなる。撮られなければ、次に攻撃するときに現れる。
    /// BossPhases が、段階が進んだときに有効にする。
    /// </summary>
    [RequireComponent(typeof(EnemyBrain), typeof(PhotoSubject), typeof(EyeArmor))]
    public class EyeVeil : MonoBehaviour
    {
        static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        static readonly int EmissiveColorId = Shader.PropertyToID("_EmissiveColor");

        [Tooltip("ふだんの見た目。消えている間は隠す")]
        [SerializeField] Renderer[] bodies = new Renderer[0];
        [Tooltip("構えている間だけ見える、うすい姿（ふだんは消しておく）")]
        [SerializeField] Renderer[] ghosts = new Renderer[0];
        [Tooltip("ふだんから出ている光など。消えている間は隠す")]
        [SerializeField] GameObject[] attachments = new GameObject[0];
        [SerializeField] Color ghostColor = new Color(0.7f, 0.9f, 1f, 0.4f);
        [SerializeField, ColorUsage(false, true)] Color ghostEmission = new Color(0.5f, 1.2f, 1.6f);
        [SerializeField, Min(0.01f)] float fadeTime = 0.25f;

        [Header("時間（秒）")]
        [Tooltip("姿を現してから、次に消えるまでの時間の範囲")]
        [SerializeField] Vector2 visibleTime = new Vector2(9f, 13f);
        [Tooltip("撮られなければ、この時間で姿を現す")]
        [SerializeField, Min(0.1f)] float hiddenTime = 9f;
        [Tooltip("撮られたときに、動けなくなる時間")]
        [SerializeField, Min(0.1f)] float exposedTime = 4f;

        [Header("演出")]
        [SerializeField] OneShotEffect vanishEffect;
        [SerializeField] SoundData vanishSound;
        [SerializeField] SoundData appearSound;

        EnemyBrain brain;
        EyeArmor armor;
        PhotoSubject subject;
        MaterialPropertyBlock block;
        float changeTime;
        float shown;

        /// <summary>姿を消しているか</summary>
        public bool IsHidden { get; private set; }

        void Awake()
        {
            brain = GetComponent<EnemyBrain>();
            armor = GetComponent<EyeArmor>();
            subject = GetComponent<PhotoSubject>();
            block = new MaterialPropertyBlock();
            ShowGhost(0f);
        }

        void OnEnable()
        {
            subject.Taken += OnTaken;
            changeTime = Time.time + 1f;
        }

        void OnDisable()
        {
            subject.Taken -= OnTaken;
            if (IsHidden) SetHidden(false);
        }

        void Update()
        {
            if (IsHidden)
            {
                PhotoCamera camera = PhotoCamera.Current;
                shown = Mathf.MoveTowards(shown, camera != null && camera.IsReady ? 1f : 0f, Time.deltaTime / fadeTime);
                ShowGhost(shown);
                // 追っている間だけ隠れていられる
                if (brain.State != EnemyState.Chase || Time.time >= changeTime) SetHidden(false);
            }
            else if (brain.State == EnemyState.Chase && Time.time >= changeTime)
            {
                SetHidden(true);
            }
        }

        void OnTaken(Photo photo)
        {
            if (!IsHidden) return;
            SetHidden(false);
            armor.Expose(exposedTime);
        }

        void SetHidden(bool hidden)
        {
            IsHidden = hidden;
            changeTime = Time.time + (hidden ? hiddenTime : Random.Range(visibleTime.x, visibleTime.y));
            shown = 0f;
            foreach (Renderer body in bodies) if (body != null) body.enabled = !hidden;
            foreach (GameObject attachment in attachments) if (attachment != null) attachment.SetActive(!hidden);
            ShowGhost(0f);
            brain.CanAttack = !hidden;
            EffectPlayer.PlayAt(vanishEffect, armor.transform.position + Vector3.up * 2f, Quaternion.identity);
            SoundPlayer.PlayAt(hidden ? vanishSound : appearSound, transform.position);
        }

        void ShowGhost(float level)
        {
            Color tint = ghostColor;
            tint.a *= level;
            foreach (Renderer ghost in ghosts)
            {
                if (ghost == null) continue;
                ghost.enabled = level > 0.001f;
                if (!ghost.enabled) continue;
                ghost.GetPropertyBlock(block);
                block.SetColor(BaseColorId, tint);
                block.SetColor(EmissiveColorId, ghostEmission * level);
                ghost.SetPropertyBlock(block);
            }
        }
    }
}
