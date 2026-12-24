namespace FrameBlast.Photography
{
    /// <summary>写真の被写体とは別に、シャッターで取れるもの（アイテムのロックオン）。PhotoCamera と同じ GameObject に付ける</summary>
    public interface IShutterCatch
    {
        /// <summary>今シャッターを切れば、何か取れるか</summary>
        bool HasCatch { get; }
    }
}
