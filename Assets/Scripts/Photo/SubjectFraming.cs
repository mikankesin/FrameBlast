using UnityEngine;

namespace FrameBlast.Photography
{
    /// <summary>1 つの被写体が、画面にどう写っているか</summary>
    public readonly struct SubjectFraming
    {
        /// <summary>写っている被写体</summary>
        public readonly PhotoSubject Subject;
        /// <summary>画面の中で写っている範囲（0〜1 の画面座標、画面外は切り取ったもの）</summary>
        public readonly Rect ScreenRect;
        /// <summary>画面に占める割合（0〜1）</summary>
        public readonly float ScreenFraction;
        /// <summary>写っている範囲の中心と、画面の中心との距離（0＝真ん中、0.71＝角）</summary>
        public readonly float CenterDistance;
        /// <summary>写りの良さ（0〜1）。大きさと中央で決まる</summary>
        public readonly float Quality;

        public SubjectFraming(PhotoSubject subject, Rect screenRect, float screenFraction, float centerDistance, float quality)
        {
            Subject = subject;
            ScreenRect = screenRect;
            ScreenFraction = screenFraction;
            CenterDistance = centerDistance;
            Quality = quality;
        }
    }
}
