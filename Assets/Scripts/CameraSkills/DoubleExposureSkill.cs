using System.Collections.Generic;
using FrameBlast.Combat;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.CameraSkills
{
    /// <summary>
    /// 二重露光。続けて撮った 2 枚目に、1 枚目が重なる。強さは、重なった分の威力の割合。
    /// ・属性が違えば、1 枚目の属性が先に当たるので、1 枚で反応が起きる
    /// ・同じ属性か、属性がなければ、その分だけ威力が増える
    /// </summary>
    public class DoubleExposureSkill : CameraSkill
    {
        [Tooltip("1 枚目を撮ってから、重ねられる時間（秒）")]
        [SerializeField, Min(0.5f)] float window = 8f;

        Element firstElement;
        float firstTime = float.NegativeInfinity;

        bool HasFirst => Time.time - firstTime <= window;

        public override string FinderNote(PhotoPreview preview) => HasFirst ? "重なる" : null;

        public override void OnTaken(Photo photo, PhotoSubject subject, IReadOnlyList<PhotoSubject> exposed)
        {
            if (photo.Mode != null) return;
            if (!HasFirst)
            {
                firstElement = photo.Element;
                firstTime = Time.time;
                return;
            }
            photo.IsDoubleExposed = true;
            if (firstElement != photo.Element && photo.Element != Element.None) photo.Underlay = firstElement;
            firstTime = float.NegativeInfinity;
        }

        public override float DamageScale(Photo photo) => photo.IsDoubleExposed && photo.Underlay == Element.None ? 1f + Strength : 1f;

        public override void OnLaunched(PhotoShot shot)
        {
            Photo photo = shot.Photo;
            if (photo.Underlay == Element.None) return;
            Hit under = new Hit(shot.Hit.BaseDamage * Strength, photo.Underlay, photo.Potency, Vector3.zero, shot.Hit.Source, reactionScale: shot.Hit.ReactionScale);
            shot.Projectile.Striking += enemy => enemy.ReceiveHit(under);
        }
    }
}
