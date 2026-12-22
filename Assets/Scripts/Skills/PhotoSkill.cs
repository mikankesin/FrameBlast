using FrameBlast.Combat;
using FrameBlast.Photography;

namespace FrameBlast.Skills
{
    /// <summary>写真 2 枚から作ったスキル。決まった回数だけ使える</summary>
    public class PhotoSkill
    {
        public SkillData Data { get; }
        public Element Element { get; }
        /// <summary>威力（装備の効果を入れる前）</summary>
        public float Power { get; }
        /// <summary>写りの良さ（2 枚の平均、0〜1）。属性の効き目になる</summary>
        public float Quality { get; }
        public int MaxUses { get; }
        public int RemainingUses { get; private set; }
        /// <summary>材料の 1 枚目（技の形）。絵を表示に使う</summary>
        public Photo First { get; }
        /// <summary>材料の 2 枚目（属性）。絵を表示に使う</summary>
        public Photo Second { get; }

        public PhotoSkill(SkillData data, Element element, float power, float quality, int uses, Photo first, Photo second)
            : this(data, element, power, quality, uses, uses, first, second) { }

        /// <summary>使いかけのスキル（セーブから戻すとき）</summary>
        public PhotoSkill(SkillData data, Element element, float power, float quality, int maxUses, int remainingUses, Photo first, Photo second)
        {
            Data = data;
            Element = element;
            Power = power;
            Quality = quality;
            MaxUses = maxUses;
            RemainingUses = remainingUses;
            First = first;
            Second = second;
        }

        /// <summary>1 回使う。残っていなければ false</summary>
        public bool Spend()
        {
            if (RemainingUses <= 0) return false;
            RemainingUses--;
            return true;
        }

        /// <summary>材料の絵を消す（スキルがなくなるとき）</summary>
        public void ReleaseImages()
        {
            First.ReleaseImage();
            Second.ReleaseImage();
        }
    }
}
