using System;
using UnityEngine;

namespace FrameBlast.Story
{
    /// <summary>場面のカメラを、ある見え方まで動かす指定。見え方は、シーンに置いた Transform の場所と向き</summary>
    [Serializable]
    public class CutsceneView
    {
        [Tooltip("カメラを置く場所と向き")]
        [SerializeField] Transform point;
        [Tooltip("前の見え方から、ここまで動く時間（秒）。短いと酔いやすい")]
        [SerializeField, Min(0f)] float moveTime = 2f;
        [Tooltip("着いてから、次へ進むまでの時間（秒）")]
        [SerializeField, Min(0f)] float holdTime = 1f;

        public Transform Point => point;
        public float MoveTime => moveTime;
        public float HoldTime => holdTime;
    }
}
