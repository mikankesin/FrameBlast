using System;

namespace FrameBlast.Saving
{
    /// <summary>図鑑がなかったころのセーブに残っている、捕まえたモンスター。読むだけで、もう書かない（今は MonsterSave）</summary>
    [Serializable]
    public class SkillSave
    {
        /// <summary>モンスターの写真</summary>
        public PhotoSave first;
    }
}
