namespace FrameBlast.Photography
{
    /// <summary>ふつうの写真の代わりに、シャッターを受け取るもの（使い捨てカメラ）。PhotoCamera と同じ GameObject に付ける</summary>
    public interface IShotReceiver
    {
        /// <summary>今、シャッターを受け取るか</summary>
        bool IsActive { get; }

        /// <summary>シャッターを切る。切れなければ、何も起こさずに false</summary>
        bool TryShoot();
    }
}
