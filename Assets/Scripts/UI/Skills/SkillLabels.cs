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
                case Element.Leaf: return "草の";
                case Element.Gravity: return "重力の";
                case Element.Light: return "光の";
                case Element.Shadow: return "影の";
                default: return "";
            }
        }

        /// <summary>例：「水　効き目 80%」</summary>
        public static string ElementDetail(PhotoSkill skill)
        {
            return skill.Element == Element.None ? "属性なし" : $"{ElementPrefix(skill.Element).TrimEnd('の')}　効き目 {skill.Potency * 100f:0}%";
        }

        /// <summary>例：「威力 36　待ち時間 14 秒」。cooldown は、装備を合わせた待ち時間（秒）</summary>
        public static string Detail(PhotoSkill skill, float cooldown) => $"威力 {Mathf.RoundToInt(skill.Power)}　待ち時間 {cooldown:0} 秒";

        /// <summary>合成の画面に出す、今のスキルと合成した後のスキル。next が null なら、今のスキルだけ</summary>
        public static string SynthesisLines(PhotoSkill current, PhotoSkill next)
        {
            if (current == null) return "";
            string now = $"今　{Name(current)}（{ElementDetail(current)}）";
            return next == null ? now : $"{now}\n<color=#3F8A55>→　{Name(next)}（{ElementDetail(next)}）</color>";
        }

        public static string Message(SynthesisResult result)
        {
            switch (result)
            {
                case SynthesisResult.NeedSkill: return "先に、モンスター図鑑の条件をそろえて、スキルを覚えてください";
                case SynthesisResult.NeedPhoto: return "写真を選んでください";
                case SynthesisResult.NoChange: return "同じ属性なら、もっとよく写った写真が必要です";
                default: return "";
            }
        }
    }
}
