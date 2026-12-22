using System;

namespace FrameBlast.Saving
{
    /// <summary>セーブに残す、素材 1 種類とその数</summary>
    [Serializable]
    public class MaterialSave
    {
        public string id;
        public int count;
    }
}
