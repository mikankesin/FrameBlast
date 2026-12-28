namespace FrameBlast.Photography
{
    /// <summary>撮られるときの、写りの良さを変えるもの（影縫い・光っている弱点など）。被写体と同じところに付ける</summary>
    public interface IPhotoQualityBoost
    {
        /// <summary>part を撮ったときの、写りの良さの倍率。変わらなければ 1</summary>
        float PhotoQualityScale(BodyPart part);
    }
}
