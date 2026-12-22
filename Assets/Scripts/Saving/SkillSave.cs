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
        /// <summary>次に使えるまでの残り時間（秒）</summary>
        public float cooldownLeft;
        public PhotoSave first;
        public PhotoSave second;

        public SkillSave() { }

        public SkillSave(PhotoSkill skill, float cooldownLeft)
        {
            id = skill.Data.Id;
            element = skill.Element.ToString();
            power = skill.Power;
            quality = skill.Quality;
            this.cooldownLeft = cooldownLeft;
            first = new PhotoSave(skill.First);
            second = new PhotoSave(skill.Second);
        }

        /// <summary>スキルに戻す。空の枠（スキルが 2 つ持てたころのセーブ）や、もうない技なら null</summary>
        public PhotoSkill ToSkill(GameDataCatalog catalog, PhotoImageStore images)
        {
            if (string.IsNullOrEmpty(id)) return null;
            SkillData data = catalog.FindSkill(id);
            if (data == null || !Enum.TryParse(element, out Element parsed)) return null;

            Photo firstPhoto = first.ToPhoto(catalog, images);
            Photo secondPhoto = second.ToPhoto(catalog, images);
            if (firstPhoto != null && secondPhoto != null)
                return new PhotoSkill(data, parsed, power, quality, firstPhoto, secondPhoto);

            firstPhoto?.ReleaseImage();
            secondPhoto?.ReleaseImage();
            return null;
        }
    }
}
