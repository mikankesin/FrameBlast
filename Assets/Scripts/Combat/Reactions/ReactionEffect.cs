using System;
using FrameBlast.Effects;
using UnityEngine;

namespace FrameBlast.Combat
{
    /// <summary>反応のときに出すエフェクトと、その出し方</summary>
    [Serializable]
    public struct ReactionEffect
    {
        public OneShotEffect effect;
        [Tooltip("大きさの倍率")]
        [Min(0f)] public float scale;
        [Tooltip("反応が起きてから出すまでの時間（秒）")]
        [Min(0f)] public float delay;
        [Tooltip("足元の地面に出すか。そうでなければ、体の中心に出す")]
        public bool onGround;
        [Tooltip("エフェクトの前を、上に向けて出すか。前に飛び散るもの（当たった瞬間のエフェクトなど）で使う")]
        public bool facesUp;
    }
}
