using System.Collections.Generic;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Skills
{
    /// <summary>
    /// スキルの決まり。
    /// ・捕まえたモンスターで、技の形と、はじめの属性が決まる
    /// ・捕まえたときの写りの良さで、技の威力が決まる
    /// ・写真を合成すると、技の属性が写真のものに変わる。写真の写りの良さが、属性の効き目になる
    /// </summary>
    [CreateAssetMenu(fileName = "SkillRecipeBook", menuName = "FrameBlast/スキルの決まり")]
    public class SkillRecipeBook : ScriptableObject
    {
        [SerializeField] List<SkillData> skills = new List<SkillData>();
        [Tooltip("捕まえたときの写りの良さによる、威力の倍率（いちばん悪いとき、いちばん良いとき）")]
        [SerializeField] Vector2 qualityPowerRange = new Vector2(0.5f, 1.5f);

        /// <summary>monster を捕まえると覚える技。なければ null（捕まえられない）</summary>
        public SkillData SkillFrom(SubjectData monster) => skills.Find(s => s.ComesFrom(monster));

        /// <summary>捕まえた写真からできるスキル。できなければ null（画面の予告にも使う）</summary>
        public PhotoSkill Learn(Photo capture)
        {
            SkillData data = SkillFrom(capture.Subject);
            if (data == null) return null;
            float power = capture.Subject.Power * capture.QualityScale(qualityPowerRange) * data.PowerScale;
            return new PhotoSkill(data, capture.Element, power, capture.Quality, capture, null);
        }

        /// <summary>skill に photo を合成して、属性を変えたスキル。変わらなければ null（写真は減らない。画面の予告にも使う）</summary>
        public PhotoSkill ChangeElement(PhotoSkill skill, Photo photo)
        {
            if (skill == null || photo == null) return null;
            // 同じ属性でも、もっとよく写った写真なら、効き目を上げられる
            bool stronger = photo.Element != Combat.Element.None && photo.Quality > skill.Potency;
            if (photo.Element == skill.Element && !stronger) return null;
            return new PhotoSkill(skill.Data, photo.Element, skill.Power, photo.Quality, skill.CapturePhoto, photo);
        }
    }
}
