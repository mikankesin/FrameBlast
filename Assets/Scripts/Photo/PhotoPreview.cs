using FrameBlast.Abilities;
using FrameBlast.Combat;

namespace FrameBlast.Photography
{
    /// <summary>
    /// 今シャッターを切ったら、どんな写真になるか。
    /// 撮影（PhotoCamera.Take）もこれを元に写真を作るので、ファインダーの表示と撮れた写真は必ず同じになる。
    /// </summary>
    public readonly struct PhotoPreview
    {
        /// <summary>主役が、画面にどう写っているか</summary>
        public readonly SubjectFraming Framing;
        /// <summary>写りの良さ（0〜1）。装備の効果を含む</summary>
        public readonly float Quality;
        /// <summary>写る部位（モンスター以外は None）</summary>
        public readonly BodyPart Part;
        public readonly ShotDirection Direction;
        public readonly ShotElevation Elevation;

        /// <summary>カメラから主役までの距離（m）</summary>
        public readonly float Distance;
        /// <summary>技の写真になるか</summary>
        public readonly bool IsTechnique;

        public PhotoSubject Subject => Framing.Subject;

        public PhotoPreview(SubjectFraming framing, float quality, BodyPart part, ShotDirection direction, ShotElevation elevation, float distance, bool isTechnique)
        {
            Framing = framing;
            Quality = quality;
            Part = part;
            Direction = direction;
            Elevation = elevation;
            Distance = distance;
            IsTechnique = isTechnique;
        }

        /// <summary>この内容の写真を作る。絵は付いていない。mode は撮ったときのモード（「ふつう」なら null）</summary>
        public Photo ToPhoto(float takenAt, CameraAbilityData mode = null)
        {
            Photo photo = new Photo(Subject.Data, Quality, Part, Direction, Elevation, takenAt, Subject.Motion, mode)
            {
                Distance = Distance,
                IsTechnique = IsTechnique,
            };
            // 敵の属性が変わる場所では、写真の属性も変わる
            if (MonsterElementField.IsActive && photo.Kind != SubjectKind.Environment) photo.Fuse(MonsterElementField.For(Subject.Data.Element), Quality);
            return photo;
        }
    }
}
