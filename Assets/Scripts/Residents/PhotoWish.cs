using System;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Residents
{
    /// <summary>住人がほしがっている写真の条件</summary>
    [Serializable]
    public class PhotoWish
    {
        [Tooltip("写っていてほしいもの。どれか 1 つが写っていればよい")]
        [SerializeField] SubjectData[] subjects = new SubjectData[0];
        [Tooltip("写っていてほしい動き。None なら、動いていなくてもよい")]
        [SerializeField] PhotoMotion motion = PhotoMotion.None;
        [Tooltip("これより良い写りでないと受け取らない（0〜1）")]
        [SerializeField, Range(0f, 1f)] float minQuality;
        [Tooltip("画面に出す条件。例：湖の写真")]
        [SerializeField] string label;

        public string Label => label;

        /// <summary>頼みごとがあるか</summary>
        public bool Exists => subjects.Length > 0;

        public bool Matches(Photo photo)
        {
            return Array.IndexOf(subjects, photo.Subject) >= 0
                && (motion == PhotoMotion.None || photo.Motion == motion)
                && photo.Quality >= minQuality;
        }
    }
}
