using System;
using UnityEngine;
using FrameBlast.Gimmicks;
using FrameBlast.Travel;

namespace FrameBlast.Guides
{
    /// <summary>案内の 1 行</summary>
    [Serializable]
    public class GuideLine
    {
        [Tooltip("出す文。{Aim} のように操作の名前（InputSystem_Actions の Player）を書くと、そのボタンの絵になる")]
        [SerializeField, TextArea(1, 3)] string text;
        [Tooltip("これをやると、次の行に進む")]
        [SerializeField] GuideGoal goal;
        [Tooltip("目標が「スイッチを入れる」のとき、そのスイッチ")]
        [SerializeField] GimmickSwitch target;
        [Tooltip("目標が「地図の目印を撮る」のとき、その目印")]
        [SerializeField] TravelPoint point;
        [Tooltip("目標が「時間がたつ」のとき、出しておく時間（秒）")]
        [SerializeField, Min(0f)] float time = 6f;

        public string Text => text;
        public GuideGoal Goal => goal;
        public GimmickSwitch Target => target;
        public TravelPoint Point => point;
        public float Time => time;
    }
}
