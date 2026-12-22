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

        /// <summary>例：「威力 36　待ち時間 14 秒」</summary>
        public static string Detail(PhotoSkill skill) => $"威力 {Mathf.RoundToInt(skill.Power)}　待ち時間 {skill.Data.Cooldown:0} 秒";

        public static string Message(SynthesisResult result)
        {
            switch (result)
            {
                case SynthesisResult.NeedTwoPhotos: return "写真を 2 枚選んでください";
                case SynthesisResult.NoShape: return "1 枚目には、技になるモンスターか攻撃の写真を選んでください";
                default: return "";
            }
        }
    }
}
