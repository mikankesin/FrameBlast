namespace FrameBlast.Photography
{
    /// <summary>写真に写る動きを持つもの。PhotoSubject と同じところか、その親に付ける</summary>
    public interface IPhotoMotion
    {
        /// <summary>今の動き。止まっていれば None</summary>
        PhotoMotion CurrentMotion { get; }
    }
}
