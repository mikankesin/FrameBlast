using System;

namespace FrameBlast.Saving
{
    /// <summary>セーブに残す、数で持つもの（素材・回復アイテム）1 種類とその数</summary>
    [Serializable]
    public class MaterialSave
    {
        public string id;
        public int count;
    }
}
