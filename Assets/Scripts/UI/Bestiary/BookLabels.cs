using FrameBlast.Bestiary;

namespace FrameBlast.UI
{
    /// <summary>モンスター図鑑の中身を、画面に出す日本語にする</summary>
    public static class BookLabels
    {
        /// <summary>例：「後ろから撮る」「スライムの火の玉を撮る」</summary>
        public static string GoalName(PhotoGoal goal)
        {
            switch (goal.Kind)
            {
                case PhotoGoalKind.Front: return "正面から撮る";
                case PhotoGoalKind.Back: return "後ろから撮る";
                case PhotoGoalKind.Side: return "横から撮る";
                case PhotoGoalKind.Above: return "上から見下ろして撮る";
                case PhotoGoalKind.Below: return "下から見上げて撮る";
                case PhotoGoalKind.Attack: return $"{goal.Attack.DisplayName}を撮る";
                default: return "大きく写す";
            }
        }

        /// <summary>例：「写り 30% 以上」</summary>
        public static string QualityNote(PhotoGoal goal) => $"写り {goal.MinQuality * 100f:0}% 以上";

        /// <summary>例：「2 / 3」</summary>
        public static string Progress(MonsterRecord record) => $"{record.DoneCount} / {record.Page.Goals.Count}";
    }
}
