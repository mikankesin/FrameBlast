using DG.Tweening;
using FrameBlast.Audio;
using UnityEngine;

namespace FrameBlast.Gimmicks
{
    /// <summary>スイッチが入ると開く扉・せり上がる足場。panel を openOffset の分だけ動かす</summary>
    public class GimmickDoor : GimmickReceiver
    {
        [Header("動き")]
        [Tooltip("動かすもの")]
        [SerializeField] Transform panel;
        [Tooltip("開いたときに動く量（panel の親から見た向き、m）")]
        [SerializeField] Vector3 openOffset = new Vector3(0f, 3f, 0f);
        [Tooltip("開くのにかかる時間（秒）")]
        [SerializeField, Min(0.05f)] float openTime = 1.4f;
        [Tooltip("スイッチが入ってから動き出すまでの時間（秒）")]
        [SerializeField, Min(0f)] float delay = 0.3f;
        [SerializeField] SoundData moveSound;

        Vector3 closedPosition;

        void Awake()
        {
            closedPosition = panel.localPosition;
        }

        void OnDestroy() => panel.DOKill();

        protected override void Apply(bool active, bool instantly)
        {
            panel.DOKill();
            Vector3 goal = active ? closedPosition + openOffset : closedPosition;
            if (instantly)
            {
                panel.localPosition = goal;
                return;
            }
            panel.DOLocalMove(goal, openTime)
                .SetDelay(active ? delay : 0f)
                .SetEase(Ease.InOutCubic)
                .OnStart(() => SoundPlayer.PlayAt(moveSound, panel.position));
        }
    }
}
