using System;
using System.Collections.Generic;
using UnityEngine;

namespace FrameBlast.Decorations
{
    /// <summary>
    /// 写真の上に置いたもの 1 つ。スタンプか、ペンの線（stamp が空のとき）。
    /// 場所は、写真の左下を (0, 0)、右上を (1, 1) とする。大きさと太さは、写真の縦を 1 とする。
    /// そのままセーブに残るので、項目の名前は変えない。
    /// </summary>
    [Serializable]
    public class DecoMark
    {
        [Header("スタンプ")]
        /// <summary>スタンプの id（DecoSet）。ペンの線なら空</summary>
        public string stamp = "";
        public Vector2 position = new Vector2(0.5f, 0.5f);
        public float size = 0.3f;
        /// <summary>左回りの角度（度）</summary>
        public float angle;
        public bool flipped;

        [Header("ペンの線")]
        /// <summary>色の番号（DecoSet.Colors）</summary>
        public int color;
        public float width;
        public List<Vector2> points = new List<Vector2>();

        public bool IsStroke => string.IsNullOrEmpty(stamp);

        public DecoMark Clone()
        {
            DecoMark copy = (DecoMark)MemberwiseClone();
            copy.points = new List<Vector2>(points);
            return copy;
        }
    }
}
