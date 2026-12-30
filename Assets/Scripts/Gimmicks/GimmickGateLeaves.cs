using System;
using DG.Tweening;
using FrameBlast.Audio;
using UnityEngine;

namespace FrameBlast.Gimmicks
{
    /// <summary>スイッチが入ると、ちょうつがいで開く扉。両開きなら、扉を 2 枚入れる</summary>
    public class GimmickGateLeaves : GimmickReceiver
    {
        [Serializable]
        class Leaf
        {
            [Tooltip("扉。原点がちょうつがい")]
            public Transform hinge;
            [Tooltip("開いたときに回る角度（度）")]
            public float openAngle = 100f;

            [NonSerialized] public Quaternion closed;
        }

        [Header("動き")]
        [SerializeField] Leaf[] leaves = new Leaf[0];
        [Tooltip("開くのにかかる時間（秒）")]
        [SerializeField, Min(0.05f)] float openTime = 2.4f;
        [Tooltip("スイッチが入ってから動き出すまでの時間（秒）")]
        [SerializeField, Min(0f)] float delay = 0.5f;
        [SerializeField] SoundData moveSound;

        void Awake()
        {
            foreach (Leaf leaf in leaves) leaf.closed = leaf.hinge.localRotation;
        }

        void OnDestroy()
        {
            foreach (Leaf leaf in leaves) leaf.hinge.DOKill();
        }

        protected override void Apply(bool active, bool instantly)
        {
            for (int i = 0; i < leaves.Length; i++)
            {
                Leaf leaf = leaves[i];
                leaf.hinge.DOKill();
                Quaternion goal = active ? leaf.closed * Quaternion.Euler(0f, leaf.openAngle, 0f) : leaf.closed;
                if (instantly)
                {
                    leaf.hinge.localRotation = goal;
                    continue;
                }
                Tween turn = leaf.hinge.DOLocalRotateQuaternion(goal, openTime).SetDelay(active ? delay : 0f).SetEase(Ease.InOutSine);
                // 音は 1 枚分だけ
                if (i == 0) turn.OnStart(() => SoundPlayer.PlayAt(moveSound, transform.position));
            }
        }
    }
}
