using System.Collections.Generic;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Skills
{
    /// <summary>
    /// スキルの決まり。
    /// ・モンスターの種類で、技の形と、はじめの属性が決まる
    /// ・モンスターの写真の写りの良さで、技の威力が決まる
    /// ・写真を合成すると、技の属性が写真のものに変わる。写真の写りの良さが、属性の効き目になる
    /// </summary>
    [CreateAssetMenu(fileName = "SkillRecipeBook", menuName = "FrameBlast/スキルの決まり")]
    public class SkillRecipeBook : ScriptableObject
    {
        [SerializeField] List<SkillData> skills = new List<SkillData>();
        [Tooltip("モンスターの写真の写りの良さによる、威力の倍率（いちばん悪いとき、いちばん良いとき）")]
        [SerializeField] Vector2 qualityPowerRange = new Vector2(0.5f, 1.5f);

        /// <summary>monster から覚える技。なければ null（覚えられない）</summary>
        public SkillData SkillFrom(SubjectData monster) => skills.Find(s => s.ComesFrom(monster));

        /// <summary>photo のモンスターから覚えるスキル。できなければ null</summary>
        public PhotoSkill Learn(Photo photo)
        {
            SkillData data = SkillFrom(photo.Subject);
            if (data == null) return null;
            float power = photo.Subject.Power * photo.QualityScale(qualityPowerRange) * data.PowerScale;
            return new PhotoSkill(data, photo.Subject.Element, power, photo.Quality, photo, null);
        }

        /// <summary>skill に photo を合成して、属性を変えたスキル。変わらなければ null（写真は減らない。画面の予告にも使う）</summary>
        public PhotoSkill ChangeElement(PhotoSkill skill, Photo photo)
        {
            if (skill == null || photo == null) return null;
            // 同じ属性でも、もっとよく写った写真なら、効き目を上げられる
            // 属性をまだ使えないときも、覚えている属性で比べる
            Combat.Element element = photo.Subject.Element;
            bool stronger = element != Combat.Element.None && photo.Quality > skill.Potency;
            if (element == skill.BaseElement && !stronger) return null;
            return new PhotoSkill(skill.Data, element, skill.Power, photo.Quality, skill.SourcePhoto, photo);
        }
    }
}
