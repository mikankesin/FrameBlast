using System.Collections.Generic;

namespace FrameBlast.Bestiary
{
    /// <summary>
    /// 見始めてから、図鑑の条件をいくつ撮ったかを数える。
    /// もう図鑑に入っている条件でも数えるので、手ほどきをやり直しても先へ進める。
    /// </summary>
    public class GoalTally
    {
        readonly Dictionary<MonsterRecord, HashSet<int>> shots = new Dictionary<MonsterRecord, HashSet<int>>();

        /// <summary>撮った条件を足して、そのモンスターで撮った条件の数を返す</summary>
        public int Add(MonsterRecord record, int goal)
        {
            if (!shots.TryGetValue(record, out HashSet<int> goals)) shots.Add(record, goals = new HashSet<int>());
            goals.Add(goal);
            return goals.Count;
        }
    }
}
