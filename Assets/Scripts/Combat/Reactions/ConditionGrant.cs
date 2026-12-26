using System;
using UnityEngine;

namespace FrameBlast.Combat
{
    /// <summary>反応が相手に付ける効果と、その時間</summary>
    [Serializable]
    public struct ConditionGrant
    {
        [Tooltip("付ける効果")]
        public ElementCondition condition;
        [Tooltip("続く時間（秒、効き目が最大のとき）")]
        [Min(0f)] public float duration;
    }
}
