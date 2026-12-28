using System;
using FrameBlast.Effects;
using UnityEngine;

namespace FrameBlast.Combat
{
    /// <summary>状態と、その間に体に出すエフェクトの組</summary>
    [Serializable]
    public struct ConditionEffect
    {
        [Tooltip("どれか 1 つでも付いていれば出す")]
        public ElementCondition condition;
        [Tooltip("半径 0.5m、高さ 1.2m の体に合わせて作る。体の大きさに合わせて伸び縮みする")]
        public LoopEffect effect;
        [Tooltip("足元に出すか。そうでなければ、体の中心に出す")]
        public bool atFeet;
        [Tooltip("頭に付けるか（弱点の光）。頭の印がない相手は、体の中心に出す")]
        public bool atHead;
    }
}
