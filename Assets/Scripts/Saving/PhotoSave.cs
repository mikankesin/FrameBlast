using System;
using FrameBlast.Combat;
using FrameBlast.Decorations;
using FrameBlast.Photography;

namespace FrameBlast.Saving
{
    /// <summary>セーブに残す写真 1 枚。絵は別のファイルにある（PhotoImageStore）</summary>
    [Serializable]
    public class PhotoSave
    {
        public string subject;
        public float quality;
        // 並びを変えても古いセーブが読めるように、番号ではなく名前で残す
        public string part;
        public string direction;
        public string elevation;
        public string motion;
        /// <summary>撮ったときのモードの能力。「ふつう」なら空</summary>
        public string mode;
        /// <summary>モードの能力が効く時間の倍率</summary>
        public float abilityTimeScale = 1f;
        public string image;

        /// <summary>技の写真か</summary>
        public bool technique;
        /// <summary>合成で変えた属性と、その効き目。変えていなければ空</summary>
        public string fusedElement;
        public float fusedPotency;
        /// <summary>撮ったときの距離（m）</summary>
        public float distance;
        /// <summary>二重露光で重ねた属性。二重露光でなければ空</summary>
        public string underlay;
        /// <summary>リターンフィルムで、一度戻ってきたか</summary>
        public bool returned;

        public PhotoDecoration decoration = new PhotoDecoration();

        public PhotoSave() { }

        /// <summary>photo が null なら、空の枠になる</summary>
        public PhotoSave(Photo photo)
        {
            if (photo == null) return;
            subject = photo.Subject.Id;
            quality = photo.Quality;
            part = photo.Part.ToString();
            direction = photo.Direction.ToString();
            elevation = photo.Elevation.ToString();
            motion = photo.Motion.ToString();
            mode = photo.Mode != null ? photo.Mode.Id : "";
            abilityTimeScale = photo.AbilityTimeScale;
            image = photo.Image != null ? photo.Picture.Id : "";
            technique = photo.IsTechnique;
            fusedElement = photo.FusedElement.HasValue ? photo.FusedElement.Value.ToString() : "";
            fusedPotency = photo.Potency;
            distance = photo.Distance;
            underlay = photo.IsDoubleExposed ? photo.Underlay.ToString() : "";
            returned = photo.HasReturned;
            // 裏で書いている間にデコが変わってもよいように、写し取る
            if (photo.Picture?.Decoration != null) decoration = photo.Picture.Decoration.Clone();
        }

        /// <summary>写真に戻す。空の枠や、もうない被写体なら null</summary>
        public Photo ToPhoto(GameDataCatalog catalog, PhotoImageStore images)
        {
            if (string.IsNullOrEmpty(subject)) return null;
            SubjectData data = catalog.FindSubject(subject);
            if (data == null) return null;

            Photo photo = new Photo(data, quality, Parse<BodyPart>(part), Parse<ShotDirection>(direction), Parse<ShotElevation>(elevation), 0f, Parse<PhotoMotion>(motion),
                string.IsNullOrEmpty(mode) ? null : catalog.FindAbility(mode));
            photo.AbilityTimeScale = abilityTimeScale;
            photo.IsTechnique = technique;
            if (!string.IsNullOrEmpty(fusedElement)) photo.Fuse(Parse<Element>(fusedElement), fusedPotency);
            photo.Distance = distance;
            photo.IsDoubleExposed = !string.IsNullOrEmpty(underlay);
            photo.Underlay = Parse<Element>(underlay);
            photo.HasReturned = returned;
            photo.AttachPicture(images.Load(image));
            photo.Picture?.Decorate(decoration, catalog.Decorations);
            return photo;
        }

        static T Parse<T>(string name) where T : struct => Enum.TryParse(name, out T value) ? value : default;
    }
}
