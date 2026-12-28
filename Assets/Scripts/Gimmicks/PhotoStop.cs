using FrameBlast.Abilities;
using FrameBlast.Audio;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Gimmicks
{
    /// <summary>
    /// 【2. 撮ると止まる】動くものを撮ると、写真のように、しばらく止まる。止まるのはこれだけで、まわりの時間は止めない。
    /// 必要な能力のモードで撮った写真に、写っていれば止まる（主役でなくてもよい）。能力を持っていなければ、印も光らない。
    /// 撮った写真には動きが残るので、止まった仕掛け（MotionSwitch）に撃って移せる。
    /// </summary>
    [RequireComponent(typeof(PhotoSubject))]
    public class PhotoStop : MonoBehaviour
    {
        [Tooltip("必要な能力。空なら、いつでも止められる")]
        [SerializeField] CameraAbilityData requiredAbility;
        [SerializeField] GimmickMotion motion;
        [Tooltip("止まる時間（秒）。写りの悪い写真のときと、良い写真のとき")]
        [SerializeField] Vector2 stopTimeRange = new Vector2(3f, 7f);
        [Tooltip("止まっている間、光るところ")]
        [SerializeField] GimmickGlow glow;
        [SerializeField] SoundData stopSound;
        [SerializeField] SoundData resumeSound;

        PhotoSubject subject;
        bool isStopped;

        void Awake()
        {
            subject = GetComponent<PhotoSubject>();
        }

        void OnEnable() => subject.Exposed += OnExposed;

        void OnDisable() => subject.Exposed -= OnExposed;

        void OnExposed(Photo photo)
        {
            if (!motion.IsPowered || !photo.Carries(requiredAbility)) return;
            motion.PauseFor(photo.AbilityTime(stopTimeRange));
            isStopped = true;
            if (glow != null) glow.SetLevel(1f);
            SoundPlayer.PlayAt(stopSound, transform.position);
        }

        void Update()
        {
            if (glow != null) glow.SetDormant(!PlayerAbilities.Allows(requiredAbility));
            if (!isStopped) return;
            float left = motion.PauseLeft;
            if (left > 0f)
            {
                if (glow != null) glow.SetTimeLeft(left);
                return;
            }
            isStopped = false;
            if (glow != null) glow.SetLevel(0f);
            SoundPlayer.PlayAt(resumeSound, transform.position);
        }
    }
}
