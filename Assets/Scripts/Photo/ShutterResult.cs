namespace FrameBlast.Photography
{
    /// <summary>シャッターを切った結果</summary>
    public enum ShutterResult
    {
        /// <summary>写真が撮れた</summary>
        Photo,
        /// <summary>写真にはならなかったが、ロックオンしたアイテムを拾えた</summary>
        ItemsOnly,
        /// <summary>何も写っていなかった</summary>
        Missed,
        /// <summary>使い捨てカメラが受け取った</summary>
        HandedOver,
    }
}
