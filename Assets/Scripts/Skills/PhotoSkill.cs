using FrameBlast.Combat;

namespace FrameBlast.Skills
{
    /// <summary>技の写真 1 枚から出る技の中身。写真の写りの良さと、図鑑のそろい具合で決まる（SkillRecipeBook）</summary>
    public readonly struct PhotoSkill
    {
        public readonly SkillData Data;
        public readonly Element Element;
        /// <summary>威力（装備の効果を入れる前）</summary>
        public readonly float Power;
        /// <summary>属性の効き目（0〜1）</summary>
        public readonly float Potency;
        /// <summary>技の大きさと、当たる広さの倍率</summary>
        public readonly float Reach;

        public PhotoSkill(SkillData data, Element element, float power, float potency, float reach)
        {
            Data = data;
            Element = element;
            Power = power;
            Potency = potency;
            Reach = reach;
        }
    }
}
