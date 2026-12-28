using DG.Tweening;
using FrameBlast.Audio;
using UnityEngine;

namespace FrameBlast.Gimmicks
{
    /// <summary>スイッチが入ると、ちょうつがいを軸に倒れる・起き上がるもの（跳ね橋など）</summary>
    public class GimmickHinge : GimmickReceiver
    {
        [Header("動き")]
        [Tooltip("回すもの。原点をちょうつがいに合わせておく")]
        [SerializeField] Transform leaf;
        [Tooltip("動いたあとの角度（leaf の親から見た向き、度）")]
        [SerializeField] Vector3 activeAngles;
        [Tooltip("動くのにかかる時間（秒）")]
        [SerializeField, Min(0.05f)] float moveTime = 4f;
        [Tooltip("スイッチが入ってから動き出すまでの時間（秒）")]
        [SerializeField, Min(0f)] float delay = 0.6f;
        [SerializeField] Ease ease = Ease.InOutSine;
        [SerializeField] SoundData moveSound;
        [Tooltip("動き終わったときの音")]
        [SerializeField] SoundData landSound;

        Quaternion rest;

        void Awake()
        {
            rest = leaf.localRotation;
        }

        void OnDestroy() => leaf.DOKill();

        protected override void Apply(bool active, bool instantly)
        {
            leaf.DOKill();
            Quaternion goal = active ? Quaternion.Euler(activeAngles) : rest;
            if (instantly)
            {
                leaf.localRotation = goal;
                return;
            }
            leaf.DOLocalRotateQuaternion(goal, moveTime)
                .SetDelay(delay)
                .SetEase(ease)
                .OnStart(() => SoundPlayer.PlayAt(moveSound, leaf.position))
                .OnComplete(() => SoundPlayer.PlayAt(landSound, leaf.position));
        }
    }
}
