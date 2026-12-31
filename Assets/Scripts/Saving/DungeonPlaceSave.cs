using System;

namespace FrameBlast.Saving
{
    /// <summary>途中でやめたダンジョンの、続きの場所（DungeonProgress の区切りの番号）</summary>
    [Serializable]
    public class DungeonPlaceSave
    {
        public string scene;
        public int section;
    }
}
