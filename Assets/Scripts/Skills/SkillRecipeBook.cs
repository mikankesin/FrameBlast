using System.Collections.Generic;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Skills
{
    /// <summary>
    /// 写真の合成の決まり。
    /// ・1 枚目の被写体で、技の形が決まる
    /// ・2 枚目の属性が、技の属性になる
    /// ・2 枚の威力と写りの良さで、技の威力と属性の効き目が決まる
    /// </summary>
    [CreateAssetMenu(fileName = "SkillRecipeBook", menuName = "FrameBlast/合成の決まり")]
    public class SkillRecipeBook : ScriptableObject
    {
        [SerializeField] List<SkillData> skills = new List<SkillData>();

        /// <summary>photo を 1 枚目にしたときの技の形。技にならなければ null</summary>
        public SkillData ShapeOf(Photo photo) => photo == null ? null : skills.Find(s => s.ComesFrom(photo.Subject));

        /// <summary>合成してできるスキル。できなければ null（写真は減らない。画面の予告にも使う）</summary>
        public PhotoSkill Combine(Photo first, Photo second)
        {
            SkillData shape = ShapeOf(first);
            if (shape == null || second == null || first == second) return null;

            float power = (PowerOf(first) + PowerOf(second)) * shape.PowerScale;
            float quality = (first.Quality + second.Quality) * 0.5f;
            return new PhotoSkill(shape, second.Element, power, quality, first, second);
        }

        static float PowerOf(Photo photo) => photo.Subject.Power * (0.5f + photo.Quality);
    }
}
