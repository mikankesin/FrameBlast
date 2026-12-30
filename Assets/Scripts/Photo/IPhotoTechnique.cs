using FrameBlast.Abilities;

namespace FrameBlast.Photography
{
    /// <summary>技の写真の決まり。PhotoCamera・PhotoLauncher と同じ GameObject に付ける（PlayerSkills）</summary>
    public interface IPhotoTechnique
    {
        /// <summary>今 subject を主役に撮ると、技の写真になるか。mode は撮るときのモード（「ふつう」なら null）</summary>
        bool CanCapture(PhotoSubject subject, CameraAbilityData mode);

        /// <summary>photo の技を出す。今は出せなければ false（写真は手札に残る）</summary>
        bool TryUse(Photo photo);
    }
}
