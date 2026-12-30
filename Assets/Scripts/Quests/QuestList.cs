using System.Collections.Generic;
using UnityEngine;

namespace FrameBlast.Quests
{
    /// <summary>クエストの一覧。メインは、この順に進む</summary>
    [CreateAssetMenu(fileName = "QuestList", menuName = "FrameBlast/クエストの一覧")]
    public class QuestList : ScriptableObject
    {
        [SerializeField] QuestData[] quests = new QuestData[0];

        public IReadOnlyList<QuestData> Quests => quests;
    }
}
