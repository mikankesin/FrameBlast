using System;

namespace FrameBlast.Saving
{
    /// <summary>セーブに残す、カメラの部品 1 つとその Lv</summary>
    [Serializable]
    public class PartSave
    {
        public string id;
        public int level;
    }
}
