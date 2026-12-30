using System;
using System.Collections.Generic;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Bestiary
{
    /// <summary>図鑑の 1 ページ。モンスター 1 種類と、技を強くするための条件</summary>
    [Serializable]
    public class MonsterBookPage
    {
        [SerializeField] SubjectData monster;
        [SerializeField, TextArea] string description;
        [Tooltip("埋まるほど、このモンスターの技の写真が強くなる")]
        [SerializeField] List<PhotoGoal> goals = new List<PhotoGoal>();

        public SubjectData Monster => monster;
        public string Description => description;
        public IReadOnlyList<PhotoGoal> Goals => goals;
    }
}
