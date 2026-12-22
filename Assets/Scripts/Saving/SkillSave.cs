using System;
using FrameBlast.Combat;
using FrameBlast.Photography;
using FrameBlast.Skills;

namespace FrameBlast.Saving
{
    /// <summary>セーブに残すスキル 1 つ。強さは作ったときの値をそのまま残す</summary>
    [Serializable]
    public class SkillSave
    {
        public string id;
        public string element;
        public float power;
        public float quality;
        public int maxUses;
        public int remainingUses;
        public PhotoSave first;
        public PhotoSave second;

        public SkillSave() { }

        /// <summary>skill が null なら、空の枠になる</summary>
        public SkillSave(PhotoSkill skill)
        {
            if (skill == null) return;
            id = skill.Data.Id;
            element = skill.Element.ToString();
            power = skill.Power;
            quality = skill.Quality;
            maxUses = skill.MaxUses;
            remainingUses = skill.RemainingUses;
            first = new PhotoSave(skill.First);
            second = new PhotoSave(skill.Second);
        }

        /// <summary>スキルに戻す。空の枠や、もうない技なら null</summary>
        public PhotoSkill ToSkill(GameDataCatalog catalog, PhotoImageStore images)
        {
            if (string.IsNullOrEmpty(id) || remainingUses <= 0) return null;
            SkillData data = catalog.FindSkill(id);
            if (data == null || !Enum.TryParse(element, out Element parsed)) return null;

            Photo firstPhoto = first.ToPhoto(catalog, images);
            Photo secondPhoto = second.ToPhoto(catalog, images);
            if (firstPhoto != null && secondPhoto != null)
                return new PhotoSkill(data, parsed, power, quality, maxUses, remainingUses, firstPhoto, secondPhoto);

            firstPhoto?.ReleaseImage();
            secondPhoto?.ReleaseImage();
            return null;
        }
    }
}
