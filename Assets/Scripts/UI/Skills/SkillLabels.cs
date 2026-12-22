using FrameBlast.Combat;
using FrameBlast.Skills;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>スキルの中身を、画面に出す日本語にする</summary>
    public static class SkillLabels
    {
        /// <summary>例：「炎のビーム」「甲羅アタック」</summary>
        public static string Name(PhotoSkill skill) => ElementPrefix(skill.Element) + skill.Data.DisplayName;

        public static string ElementPrefix(Element element)
        {
            switch (element)
            {
                case Element.Water: return "水の";
                case Element.Fire: return "炎の";
                case Element.Thunder: return "雷の";
                case Element.Ice: return "氷の";
                default: return "";
            }
        }

        /// <summary>例：「水　効き目 80%」</summary>
        public static string ElementDetail(PhotoSkill skill)
        {
            return skill.Element == Element.None ? "属性なし" : $"{ElementPrefix(skill.Element).TrimEnd('の')}　効き目 {skill.Potency * 100f:0}%";
        }

        /// <summary>例：「威力 36　待ち時間 14 秒」</summary>
        public static string Detail(PhotoSkill skill) => $"威力 {Mathf.RoundToInt(skill.Power)}　待ち時間 {skill.Data.Cooldown:0} 秒";

        public static string Message(SynthesisResult result)
        {
            switch (result)
            {
                case SynthesisResult.NeedSkill: return "先に、使い捨てカメラでモンスターを捕まえて、スキルを覚えてください";
                case SynthesisResult.NeedPhoto: return "写真を選んでください";
                case SynthesisResult.NoChange: return "今のスキルと同じ属性です。もっとよく写った写真なら、属性の効き目を上げられます";
                default: return "";
            }
        }
    }
}
