using System.Collections.Generic;

namespace FrameBlast.Photography
{
    /// <summary>
    /// 付けている間ずっと、撮り方や撃ち方を変えるもの（カメラスキル）。
    /// PhotoCamera・PhotoLauncher と同じ GameObject に付ける（PlayerCameraSkills）。
    /// </summary>
    public interface IPhotoPassive
    {
        /// <summary>今撮ったときの、写りの良さの倍率</summary>
        float QualityScale { get; }
        /// <summary>次に撮れるまでの時間の倍率</summary>
        float ShutterScale { get; }

        /// <summary>今撮ると働くことを、ファインダーに短く出す言葉。なければ null</summary>
        string FinderNote(PhotoPreview preview);

        /// <summary>写真が撮れたとき。手札に入る前に呼ぶ。exposed は、写っていたもの全部</summary>
        void OnTaken(Photo photo, PhotoSubject subject, IReadOnlyList<PhotoSubject> exposed);

        /// <summary>photo を撃つときの、威力の倍率</summary>
        float DamageScale(Photo photo);

        /// <summary>写真 1 枚が、弾になって飛び出したとき</summary>
        void OnLaunched(PhotoShot shot);
    }
}
