using System;
using System.Collections.Generic;
using UnityEngine;

namespace FrameBlast.Decorations
{
    /// <summary>プレイヤーが自分で作って残したフレーム（マイフレーム）。どの写真にも使える</summary>
    [DisallowMultipleComponent]
    public class MyFrames : MonoBehaviour
    {
        [Tooltip("残せる数")]
        [SerializeField, Min(1)] int limit = 12;

        readonly List<DecoFrame> frames = new List<DecoFrame>();

        public event Action Changed;

        public IReadOnlyList<DecoFrame> All => frames;
        public int Limit => limit;
        public bool IsFull => frames.Count >= limit;

        /// <summary>frame と同じものを、もう残してあるか</summary>
        public bool Contains(DecoFrame frame) => frames.Exists(f => f.Matches(frame));

        /// <summary>frame を写し取って残す。いっぱいか、もう同じものがあれば false</summary>
        public bool Add(DecoFrame frame)
        {
            if (frame.IsNone || IsFull || Contains(frame)) return false;
            frames.Add(frame.Clone());
            Changed?.Invoke();
            return true;
        }

        /// <summary>frame と同じものを消す。もう貼ってある写真のフレームは、そのまま残る</summary>
        public void Remove(DecoFrame frame)
        {
            if (frames.RemoveAll(f => f.Matches(frame)) > 0) Changed?.Invoke();
        }

        /// <summary>セーブしてあったものに戻す</summary>
        public void Restore(IEnumerable<DecoFrame> saved)
        {
            frames.Clear();
            frames.AddRange(saved);
        }
    }
}
