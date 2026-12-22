using System;
using UnityEngine;

namespace FrameBlast.Photography
{
    /// <summary>写りの良さと構図の判定に使う数値</summary>
    [Serializable]
    public class FramingSettings
    {
        [Tooltip("被写体が画面のこの割合を占めたら、大きさは満点（0〜1）。0.25 なら画面の 1/4")]
        [Range(0.01f, 1f)] public float fullSizeScreenFraction = 0.25f;

        [Tooltip("これより小さくしか写っていないものは、写っていないとみなす（画面の割合）")]
        [Range(0f, 0.1f)] public float minScreenFraction = 0.002f;

        [Tooltip("写りの良さに対する「中央」の効き具合。0 なら大きさだけ、1 なら端に写ると 0 になる")]
        [Range(0f, 1f)] public float centerWeight = 0.5f;

        [Tooltip("主役を決めるとき、写っている範囲をこれだけ広げて考える（画面の割合）")]
        [Range(0f, 0.2f)] public float aimMargin = 0.01f;

        [Tooltip("攻撃（火の玉など）のときの、主役を決める範囲の広げ方。小さくて速いので、大きめにして撮りやすくする")]
        [Range(0f, 0.2f)] public float attackAimMargin = 0.06f;

        [Tooltip("さえぎる物として扱うレイヤー")]
        public LayerMask occlusionMask = ~0;

        [Tooltip("この角度（度）より上から撮ると、上から見下ろした写真（俯瞰）になる")]
        [Range(0f, 90f)] public float highAngle = 30f;

        [Tooltip("この角度（度）より下から撮ると、下から見上げた写真（あおり）になる")]
        [Range(0f, 90f)] public float lowAngle = 15f;
    }
}
