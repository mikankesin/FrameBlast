using FrameBlast.Bestiary;
using FrameBlast.Combat;
using FrameBlast.Photography;
using FrameBlast.Skills;

namespace FrameBlast.UI
{
    /// <summary>技の中身を、画面に出す日本語にする</summary>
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
        public static string ElementDetail(Element element, float potency)
        {
            return element == Element.None ? "属性なし" : $"{ElementPrefix(element).TrimEnd('の')}　効き目 {potency * 100f:0}%";
        }

        /// <summary>図鑑のそろい具合と、技の威力。例：「威力 ×1.2　そろうと ×1.5 で、範囲も広がる」</summary>
        public static string BookPower(MonsterRecord record, SkillRecipeBook recipes)
        {
            string now = $"威力 ×{recipes.PowerOf(record):0.0}";
            return record.IsComplete ? now + "　範囲も広い" : $"{now}　そろうと ×{recipes.CompletePower:0.0} で、範囲も広がる";
        }

        /// <summary>合成の画面に出す、今の技と、合成した後の技。canFuse でなければ、今の技だけ</summary>
        public static string SynthesisLines(PhotoSkill skill, Photo material, bool canFuse)
        {
            string now = $"今　{Name(skill)}（{ElementDetail(skill.Element, skill.Potency)}）";
            if (!canFuse) return now;
            string next = ElementPrefix(material.Element) + skill.Data.DisplayName;
            return $"{now}\n<color=#3F8A55>→　{next}（{ElementDetail(material.Element, material.Quality)}）</color>";
        }
    }
}
