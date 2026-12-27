using System;
using UnityEngine;

namespace FrameBlast.Bosses
{
    /// <summary>ボスの段階 1 つ分。体力がここまで減ったら、攻撃が変わる</summary>
    [Serializable]
    public class BossPhase
    {
        [Tooltip("体力の割合がこれ以下になったら始まる")]
        [Range(0f, 1f)] public float healthRatio = 0.5f;
        [Tooltip("始まるときに、ほえる時間（秒）")]
        [Min(0f)] public float roarTime = 2f;
        [Tooltip("この段階から使うもの（攻撃・姿を消すなど）")]
        public Behaviour[] enables = new Behaviour[0];
        [Tooltip("この段階から使わなくなるもの")]
        public Behaviour[] disables = new Behaviour[0];
    }
}
