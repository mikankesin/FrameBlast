using FrameBlast.Combat;

namespace FrameBlast.Photography
{
    /// <summary>撃った写真の中身（何が・どう写っているか）を受け取るもの。写真が当たると呼ばれる</summary>
    public interface IPhotoReceiver
    {
        /// <summary>写真が当たった。絵（Photo.Image）はこのあと消えるので、残したいときは写し取る</summary>
        void ReceivePhoto(Photo photo, Hit hit);
    }
}
