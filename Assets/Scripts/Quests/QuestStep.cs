using System;
using FrameBlast.Abilities;
using UnityEngine;

namespace FrameBlast.Quests
{
    /// <summary>クエストの目的 1 つ。上から順に進む</summary>
    [Serializable]
    public class QuestStep
    {
        [Tooltip("すること。例：南の荒野の遺跡へ行く")]
        [SerializeField] string text;
        [Tooltip("やり方が分かりにくいときの助言。クエストの画面だけに出す。なければ空")]
        [SerializeField, TextArea(1, 2)] string hint;
        [SerializeField] QuestGoal goal;
        [Tooltip("行き先（QuestPlace の id）。目印を出す場所。空なら、目印は出ない")]
        [SerializeField] string place;
        [Tooltip("goal が「能力を手に入れる」のとき")]
        [SerializeField] CameraAbilityData ability;
        [Tooltip("ダンジョンのシーンの名前か、物語の場面・遺跡番の話の id")]
        [SerializeField] string key;

        public string Text => text;
        public string Hint => hint;
        public QuestGoal Goal => goal;
        public string Place => place;
        public CameraAbilityData Ability => ability;
        public string Key => key;
    }
}
