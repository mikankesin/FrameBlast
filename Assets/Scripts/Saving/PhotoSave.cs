using System;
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
            photo.AttachPicture(images.Load(image));
            photo.Picture?.Decorate(decoration, catalog.Decorations);
            return photo;
        }

        static T Parse<T>(string name) where T : struct => Enum.TryParse(name, out T value) ? value : default;
    }
}
