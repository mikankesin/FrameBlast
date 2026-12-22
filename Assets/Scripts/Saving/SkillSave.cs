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
        /// <summary>属性の効き目</summary>
        public float quality;
        /// <summary>次に使えるまでの残り時間（秒）</summary>
        public float cooldownLeft;
        /// <summary>捕まえたときの写真</summary>
        public PhotoSave first;
        /// <summary>属性を変えるのに使った写真。なければ空</summary>
        public PhotoSave second;

        public SkillSave() { }

        public SkillSave(PhotoSkill skill, float cooldownLeft)
        {
            id = skill.Data.Id;
            element = skill.Element.ToString();
            power = skill.Power;
            quality = skill.Potency;
            this.cooldownLeft = cooldownLeft;
            first = new PhotoSave(skill.CapturePhoto);
            second = new PhotoSave(skill.ElementPhoto);
        }

        /// <summary>スキルに戻す。空の枠（スキルが 2 つ持てたころのセーブ）や、もうない技なら null</summary>
        public PhotoSkill ToSkill(GameDataCatalog catalog, PhotoImageStore images)
        {
            if (string.IsNullOrEmpty(id)) return null;
            SkillData data = catalog.FindSkill(id);
            if (data == null || !Enum.TryParse(element, out Element parsed)) return null;

            Photo capture = first.ToPhoto(catalog, images);
            return capture != null ? new PhotoSkill(data, parsed, power, quality, capture, second.ToPhoto(catalog, images)) : null;
        }
    }
}
