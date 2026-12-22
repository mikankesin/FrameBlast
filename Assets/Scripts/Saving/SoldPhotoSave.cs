using System;

namespace FrameBlast.Saving
{
    /// <summary>セーブに残す、最近売った写真の被写体 1 つ。続けて売ったときの値下がりを戻すのに使う</summary>
    [Serializable]
    public class SoldPhotoSave
    {
        public string subject;
        /// <summary>最近売った枚数（時間がたって減った分を引いたもの）</summary>
        public float count;
    }
}
