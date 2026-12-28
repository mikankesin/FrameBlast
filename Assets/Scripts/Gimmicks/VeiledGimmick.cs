using FrameBlast.Abilities;
using FrameBlast.Audio;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Gimmicks
{
    /// <summary>
    /// 【見通しのレンズ】ふだんは姿の見えない仕掛け。「見通す」モードで構えると、うっすら見える（GhostView）。
    /// その写真に写ると「現像」されて、しばらく姿を現す。姿を現している間だけ、狙ったり、ほかのモードで撮ったりできる。
    /// 仕掛けを動かし終わったら、もう消えない。
    /// </summary>
    [RequireComponent(typeof(GhostView))]
    public class VeiledGimmick : MonoBehaviour
    {
        [SerializeField] PhotoSubject subject;
        [Tooltip("本当の姿。消えている間は隠す")]
        [SerializeField] Renderer[] bodies = new Renderer[0];
        [Tooltip("消えている間は狙えない的。なければ空")]
        [SerializeField] GimmickTarget target;
        [Tooltip("これが入ったら、もう消えない。なければ空")]
        [SerializeField] GimmickSwitch keeper;
        [Tooltip("撮られてから、姿が見えている時間（秒）。写りの悪い写真のときと、良い写真のとき")]
        [SerializeField] Vector2 revealedTime = new Vector2(14f, 24f);
        [Tooltip("また消える前に、点滅して知らせる時間（秒）")]
        [SerializeField, Min(0f)] float warningTime = 2.5f;
        [SerializeField] SoundData revealSound;
        [SerializeField] SoundData vanishSound;

        GhostView ghost;
        float hideTime;

        /// <summary>姿を消しているか</summary>
        public bool IsHidden { get; private set; }

        bool IsKept => keeper != null && keeper.IsOn;

        void Awake()
        {
            ghost = GetComponent<GhostView>();
        }

        void Start() => SetHidden(!IsKept);

        void OnEnable() => subject.Exposed += OnExposed;

        void OnDisable() => subject.Exposed -= OnExposed;

        void OnExposed(Photo photo)
        {
            if (IsKept || !ghost.Develops(photo)) return;
            hideTime = Mathf.Max(hideTime, Time.time + photo.AbilityTime(revealedTime));
            if (!IsHidden) return;
            SetHidden(false);
            SoundPlayer.PlayAt(revealSound, subject.transform.position);
        }

        void Update()
        {
            if (IsHidden) return;
            if (IsKept)
            {
                ghost.Hint = 0f;
                return;
            }
            float left = hideTime - Time.time;
            ghost.Hint = left < warningTime ? Mathf.PingPong(left * 4f, 1f) : 0f;
            if (left > 0f) return;
            SetHidden(true);
            SoundPlayer.PlayAt(vanishSound, subject.transform.position);
        }

        void SetHidden(bool hidden)
        {
            IsHidden = hidden;
            ghost.IsHidden = hidden;
            ghost.Hint = 0f;
            if (target != null) target.enabled = !hidden;
            foreach (Renderer body in bodies) if (body != null) body.enabled = !hidden;
        }
    }
}
