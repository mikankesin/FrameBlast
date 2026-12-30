using FrameBlast.Abilities;
using FrameBlast.Combat;
using FrameBlast.Photography;

namespace FrameBlast.Skills
{
    /// <summary>
    /// モンスターから覚えたスキル。何度でも使える（待ち時間は PlayerSkills が数える）。
    /// 写真を合成すると、属性が変わる。写真の持ち主は図鑑（MonsterRecord）で、ここでは借りて見せるだけ。
    /// </summary>
    public class PhotoSkill
    {
        public SkillData Data { get; }
        /// <summary>今の属性。属性を使えるようになるまでは、どれも無属性（PlayerAbilities.AllowsElements）</summary>
        public Element Element => PlayerAbilities.AllowsElements ? BaseElement : Element.None;
        /// <summary>覚えている属性。まだ使えなくても、使えるようになったら出る</summary>
        public Element BaseElement { get; }
        /// <summary>威力（装備の効果を入れる前）。元の写真の写りで決まる</summary>
        public float Power { get; }
        /// <summary>属性の効き目（0〜1）。属性の元になった写真の写りの良さ</summary>
        public float Potency { get; }
        /// <summary>元になった、モンスターの写真</summary>
        public Photo SourcePhoto { get; }
        /// <summary>属性を変えるのに使った写真。変えていなければ null</summary>
        public Photo ElementPhoto { get; }

        public PhotoSkill(SkillData data, Element element, float power, float potency, Photo sourcePhoto, Photo elementPhoto)
        {
            Data = data;
            BaseElement = element;
            Power = power;
            Potency = potency;
            SourcePhoto = sourcePhoto;
            ElementPhoto = elementPhoto;
        }
    }
}
