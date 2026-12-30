using System;

namespace FrameBlast.Saving
{
    /// <summary>セーブに残す、始まったクエスト 1 つの進み具合</summary>
    [Serializable]
    public class QuestSave
    {
        public string id;
        /// <summary>終わった目的の数</summary>
        public int step;
    }
}
