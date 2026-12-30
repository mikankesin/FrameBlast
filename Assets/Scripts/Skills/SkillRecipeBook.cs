using System.Collections.Generic;
using FrameBlast.Bestiary;
using FrameBlast.Combat;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Skills
{
    /// <summary>
    /// 技の写真の決まり。
    /// ・モンスターの種類で、技の形が決まる
    /// ・その写真の写りの良さと、図鑑のそろい具合で、技の威力が決まる
    /// ・図鑑の条件が全部そろうと、技が大きくなって、当たる範囲も広がる
    /// ・写真を合成すると、技の属性が写真のものに変わる。写真の写りの良さが、属性の効き目になる
    /// </summary>
    [CreateAssetMenu(fileName = "SkillRecipeBook", menuName = "FrameBlast/スキルの決まり")]
    public class SkillRecipeBook : ScriptableObject
    {
        [SerializeField] List<SkillData> skills = new List<SkillData>();
        [Tooltip("技の写真の写りの良さによる、威力の倍率（いちばん悪いとき、いちばん良いとき）")]
        [SerializeField] Vector2 qualityPowerRange = new Vector2(0.5f, 1.5f);

        [Header("図鑑で強くなる")]
        [Tooltip("図鑑の条件が 1 つ埋まるごとに、足す威力の倍率")]
        [SerializeField, Min(0f)] float goalBonus = 0.1f;
        [Tooltip("図鑑の条件が全部そろったときの、威力の倍率")]
        [SerializeField, Min(1f)] float completePower = 1.5f;
        [Tooltip("図鑑の条件が全部そろったときの、技の大きさと当たる広さの倍率")]
        [SerializeField, Min(1f)] float completeReach = 1.25f;

        public float CompletePower => completePower;

        /// <summary>monster の技。なければ null</summary>
        public SkillData SkillFrom(SubjectData monster) => skills.Find(s => s.ComesFrom(monster));

        /// <summary>図鑑のそろい具合による、威力の倍率。record は、図鑑にないモンスターなら null</summary>
        public float PowerOf(MonsterRecord record)
        {
            if (record == null) return 1f;
            return record.IsComplete ? completePower : 1f + goalBonus * record.DoneCount;
        }

        /// <summary>photo を撃ったら出る技。record は、写っているモンスターの図鑑の記録（なければ null）</summary>
        public PhotoSkill Read(Photo photo, MonsterRecord record)
        {
            SkillData data = SkillFrom(photo.Subject);
            float power = photo.Subject.Power * photo.QualityScale(qualityPowerRange) * data.PowerScale * PowerOf(record);
            return new PhotoSkill(data, photo.Element, power, photo.Potency, record != null && record.IsComplete ? completeReach : 1f);
        }

        /// <summary>技の写真に material を合成すると、属性か効き目が変わるか</summary>
        public bool CanFuse(Photo technique, Photo material)
        {
            if (material.BaseElement != technique.BaseElement) return true;
            // 同じ属性でも、もっとよく写った写真なら、効き目を上げられる
            return material.BaseElement != Element.None && material.Quality > technique.Potency;
        }
    }
}
