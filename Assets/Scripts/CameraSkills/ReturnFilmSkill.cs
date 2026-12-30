using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.CameraSkills
{
    /// <summary>
    /// リターンフィルム。よく写った写真を 1 枚で撃つと、一度だけ手札に戻ってくる。強さは、戻ってくるのに要る写りの良さ。
    /// 戻ってきた写真は、少し弱くなる（PhotoLauncher）。
    /// </summary>
    public class ReturnFilmSkill : CameraSkill
    {
        public override string FinderNote(PhotoPreview preview) => preview.Quality >= Strength && !preview.IsTechnique ? "リターン" : null;

        public override void OnLaunched(PhotoShot shot)
        {
            Photo photo = shot.Photo;
            if (!shot.IsSolo || photo.HasReturned || photo.IsTechnique || photo.Quality < Strength) return;
            // 飛んでいる紙が消えると絵も消えるので、今のうちに写しておく
            Photo copy = photo.Copy();
            copy.HasReturned = true;
            PhotoAlbum album = Owner.Launcher.Album;
            shot.Projectile.Finished += _ =>
            {
                if (album == null || album.IsFull || photo.IsGivenBack) copy.ReleaseImage();
                else album.Add(copy);
            };
        }
    }
}
