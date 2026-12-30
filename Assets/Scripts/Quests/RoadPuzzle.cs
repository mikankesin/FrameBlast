using System.Collections.Generic;
using FrameBlast.Gimmicks;
using UnityEngine;

namespace FrameBlast.Quests
{
    /// <summary>道ばたの謎 1 つ。解いた数を、クエストの画面で数える。解いたかどうかは、宝箱が出たかで見る</summary>
    public class RoadPuzzle : MonoBehaviour
    {
        static readonly List<RoadPuzzle> all = new List<RoadPuzzle>();

        [Tooltip("解くと出る宝箱")]
        [SerializeField] GimmickReveal reward;

        /// <summary>今のシーンにある数</summary>
        public static int Count => all.Count;

        /// <summary>そのうち、解いた数</summary>
        public static int SolvedCount
        {
            get
            {
                int solved = 0;
                foreach (RoadPuzzle puzzle in all) if (puzzle.reward.IsActive) solved++;
                return solved;
            }
        }

        void OnEnable() => all.Add(this);

        void OnDisable() => all.Remove(this);
    }
}
