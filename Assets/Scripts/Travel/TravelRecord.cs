using FrameBlast.Photography;

namespace FrameBlast.Travel
{
    /// <summary>写真に収めた目印 1 つ。初めて撮ったときの絵を持つ</summary>
    public class TravelRecord
    {
        /// <summary>TravelPoint の id</summary>
        public string PointId { get; }
        /// <summary>初めて撮ったときの絵。なければ null</summary>
        public PhotoPicture Picture { get; }

        public TravelRecord(string pointId, PhotoPicture picture)
        {
            PointId = pointId;
            Picture = picture;
        }
    }
}
