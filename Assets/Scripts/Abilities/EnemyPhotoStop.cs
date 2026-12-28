using System;
using FrameBlast.Audio;
using FrameBlast.Enemies;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Abilities
{
    /// <summary>
    /// 【止めるシャッター】敵を撮ると、写真のように、その場でしばらく止まる。攻撃の瞬間を撮ると長く止まる。
    /// 止まったあとの少しの間は、撮っても止まらない（続けて撮って、ずっと止めておけないように）。
    /// 能力を持っていなければ、何も起きない。
    /// </summary>
    [RequireComponent(typeof(EnemyBrain), typeof(PhotoSubject))]
    public class EnemyPhotoStop : MonoBehaviour
    {
        static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        [SerializeField] CameraAbilityData requiredAbility;

        [Header("止まる時間（秒）。写りの悪い写真のときと、良い写真のとき")]
        [SerializeField] Vector2 calmTime = new Vector2(1.2f, 2.2f);
        [Tooltip("攻撃している瞬間を撮ったとき")]
        [SerializeField] Vector2 attackTime = new Vector2(2.4f, 4f);
        [Tooltip("動き出してから、次に止められるまでの時間（秒）")]
        [SerializeField, Min(0f)] float cooldown = 3f;

        [Header("見た目と音")]
        [SerializeField] StopFrameEffect frame;
        [Tooltip("体の当たり判定に対する、枠の大きさの倍率。腕が大きくはみ出す敵は、大きくする")]
        [SerializeField, Min(0.1f)] float frameScale = 1f;
        [Tooltip("止まっている間、色を変える体")]
        [SerializeField] Renderer[] bodies = new Renderer[0];
        [Tooltip("止まっている間、体の色にかける色")]
        [SerializeField] Color stoppedTint = new Color(0.5f, 0.62f, 0.8f);
        [SerializeField] SoundData stopSound;
        [SerializeField] SoundData resumeSound;

        EnemyBrain brain;
        PhotoSubject subject;
        MaterialPropertyBlock block;
        StopFrameEffect shownFrame;
        float timeLeft;
        float readyTime;

        /// <summary>止まっているか</summary>
        public bool IsActive => timeLeft > 0f;

        /// <summary>止まったとき（止まる時間、秒）</summary>
        public event Action<float> Stopped;

        void Awake()
        {
            brain = GetComponent<EnemyBrain>();
            subject = GetComponent<PhotoSubject>();
            block = new MaterialPropertyBlock();
        }

        void OnEnable()
        {
            subject.Taken += OnTaken;
            brain.StateChanged += OnStateChanged;
        }

        void OnDisable()
        {
            subject.Taken -= OnTaken;
            brain.StateChanged -= OnStateChanged;
            if (IsActive) End();
        }

        void OnTaken(Photo photo)
        {
            if (!PlayerAbilities.Allows(requiredAbility) || IsActive || Time.time < readyTime || !CanStop()) return;
            Begin(photo.QualityScale(brain.State == EnemyState.Attack ? attackTime : calmTime));
        }

        /// <summary>眠っているヌシや、物のふりをしている間は止めない（正体が分かってしまう）。倒れた・凍ったは、もう止まっている</summary>
        bool CanStop()
        {
            if (!brain.enabled) return false;
            switch (brain.State)
            {
                case EnemyState.Disguise:
                case EnemyState.Down:
                case EnemyState.Immobilized:
                case EnemyState.Dead:
                case EnemyState.Captured:
                    return false;
                default:
                    return true;
            }
        }

        void Begin(float time)
        {
            timeLeft = time;
            brain.IsStopped = true;
            Tint(true);
            shownFrame = Instantiate(frame);
            Bounds body = brain.BodyBounds;
            body.size *= frameScale;
            shownFrame.Show(body, time);
            SoundPlayer.PlayAt(stopSound, transform.position);
            Stopped?.Invoke(time);
        }

        void Update()
        {
            if (!IsActive) return;
            timeLeft -= Time.deltaTime;
            if (timeLeft > 0f) return;
            SoundPlayer.PlayAt(resumeSound, transform.position);
            End();
        }

        // 止まっている間に倒した・構えを崩したら、そこで終わりにして、倒れる動きを見せる
        void OnStateChanged(EnemyState state)
        {
            if (IsActive && !CanStop()) End();
        }

        void End()
        {
            timeLeft = 0f;
            readyTime = Time.time + cooldown;
            brain.IsStopped = false;
            Tint(false);
            if (shownFrame != null) shownFrame.Hide();
        }

        void Tint(bool stopped)
        {
            foreach (Renderer part in bodies)
            {
                if (part == null) continue;
                if (!stopped)
                {
                    part.SetPropertyBlock(null);
                    continue;
                }
                part.GetPropertyBlock(block);
                block.SetColor(BaseColorId, part.sharedMaterial.GetColor(BaseColorId) * stoppedTint);
                part.SetPropertyBlock(block);
            }
        }
    }
}
