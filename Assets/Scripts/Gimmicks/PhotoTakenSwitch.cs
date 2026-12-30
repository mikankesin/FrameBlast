using UnityEngine;
using FrameBlast.Photography;

namespace FrameBlast.Gimmicks
{
    /// <summary>
    /// 【撮ると入る】写真に撮られると入るスイッチ（枠の印の石碑）。
    /// 写りの良さを決めておくと、近づいて大きく撮るまで入らない。
    /// 端に写っただけでも入るようにして、duration を短くすると、「何本かを 1 枚に収める」仕掛けになる。
    /// </summary>
    [RequireComponent(typeof(PhotoSubject))]
    public class PhotoTakenSwitch : GimmickSwitch
    {
        [Header("撮ると入る")]
        [Tooltip("必要な写りの良さ。0 なら、写っていれば何でもよい")]
        [SerializeField, Range(0f, 1f)] float minQuality;
        [Tooltip("主役でなくても、写っていれば入るか")]
        [SerializeField] bool countsAnyAppearance;

        PhotoSubject subject;

        void Awake()
        {
            subject = GetComponent<PhotoSubject>();
        }

        void OnEnable()
        {
            subject.Taken += OnTaken;
            subject.Exposed += OnExposed;
        }

        void OnDisable()
        {
            subject.Taken -= OnTaken;
            subject.Exposed -= OnExposed;
        }

        void OnExposed(Photo photo)
        {
            if (countsAnyAppearance) TurnOn();
        }

        void OnTaken(Photo photo)
        {
            if (countsAnyAppearance) return;
            if (photo.Quality >= minQuality) TurnOn();
            else if (!IsOn) Refuse();
        }
    }
}
