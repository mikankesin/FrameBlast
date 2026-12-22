using FrameBlast.Combat;
using FrameBlast.Photography;

namespace FrameBlast.Skills
{
    /// <summary>
    /// 捕まえたモンスターから覚えたスキル。何度でも使える（待ち時間は PlayerSkills が数える）。
    /// 写真を合成すると、属性が変わる。
    /// </summary>
    public class PhotoSkill
    {
        public SkillData Data { get; }
        public Element Element { get; }
        /// <summary>威力（装備の効果を入れる前）。捕まえたときの写りで決まる</summary>
        public float Power { get; }
        /// <summary>属性の効き目（0〜1）。属性の元になった写真の写りの良さ</summary>
        public float Potency { get; }
        /// <summary>捕まえたときの写真</summary>
        public Photo CapturePhoto { get; }
        /// <summary>属性を変えるのに使った写真。変えていなければ null</summary>
        public Photo ElementPhoto { get; }

        public PhotoSkill(SkillData data, Element element, float power, float potency, Photo capturePhoto, Photo elementPhoto)
        {
            Data = data;
            Element = element;
            Power = power;
            Potency = potency;
            CapturePhoto = capturePhoto;
            ElementPhoto = elementPhoto;
        }

        /// <summary>絵を消す（スキルがなくなるとき）。next が引き継いだ写真の絵は残す</summary>
        public void ReleaseImages(PhotoSkill next = null)
        {
            Release(CapturePhoto, next);
            Release(ElementPhoto, next);
        }

        static void Release(Photo photo, PhotoSkill next)
        {
            if (photo == null) return;
            if (next != null && (next.CapturePhoto == photo || next.ElementPhoto == photo)) return;
            photo.ReleaseImage();
        }
    }
}
