using System;
using UnityEngine;

namespace FrameBlast.Story
{
    /// <summary>紙芝居の中身。話の数と、1 話ごとの絵・言葉・見せる長さを、ここで変えられる</summary>
    [CreateAssetMenu(menuName = "FrameBlast/Picture Story", fileName = "PictureStory")]
    public class PictureStoryData : ScriptableObject
    {
        [Tooltip("ダンジョンを 1 つクリアするごとに、上から 1 話ずつ見せる")]
        [SerializeField] Chapter[] chapters = new Chapter[0];

        public int ChapterCount => chapters.Length;

        public Page[] PagesOf(int chapter) => chapters[chapter].Pages;

        /// <summary>1 話</summary>
        [Serializable]
        public class Chapter
        {
            [SerializeField] Page[] pages = new Page[0];

            public Page[] Pages => pages;
        }

        /// <summary>1 枚の絵</summary>
        [Serializable]
        public class Page
        {
            [Tooltip("16:9 の絵")]
            [SerializeField] Sprite picture;
            [Tooltip("絵の下に出す、短い 1 文")]
            [SerializeField, TextArea(1, 3)] string line;
            [Tooltip("絵が出てから、次へ進むまでの時間（秒）")]
            [SerializeField, Min(1f)] float time = 7f;

            public Sprite Picture => picture;
            public string Line => line;
            public float Time => time;
        }
    }
}
