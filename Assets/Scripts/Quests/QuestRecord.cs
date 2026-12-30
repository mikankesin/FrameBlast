namespace FrameBlast.Quests
{
    /// <summary>クエスト 1 つの、今の進み具合</summary>
    public class QuestRecord
    {
        public QuestRecord(QuestData data) => Data = data;

        public QuestData Data { get; }
        /// <summary>始まっているか。まだなら、一覧に出さない</summary>
        public bool IsStarted { get; internal set; }
        /// <summary>終わった目的の数。次にすることは、この番号の目的</summary>
        public int Step { get; internal set; }

        public bool IsFinished => Step >= Data.Steps.Count;
        public bool IsActive => IsStarted && !IsFinished;
        /// <summary>今すること。終わっていれば null</summary>
        public QuestStep Current => IsFinished ? null : Data.Steps[Step];
    }
}
