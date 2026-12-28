using System;
using FrameBlast.Photography;
using FrameBlast.Travel;

namespace FrameBlast.Saving
{
    /// <summary>セーブに残す、写真に収めた目印 1 つ</summary>
    [Serializable]
    public class TravelSave
    {
        public string point;
        public string image;

        public TravelSave() { }

        public TravelSave(TravelRecord record)
        {
            point = record.PointId;
            image = record.Picture != null && record.Picture.Image != null ? record.Picture.Id : "";
        }

        public TravelRecord ToRecord(PhotoImageStore images) => new TravelRecord(point, images.Load(image));
    }
}
