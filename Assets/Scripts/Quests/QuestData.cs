using System.Collections.Generic;
using FrameBlast.Residents;
using UnityEngine;

namespace FrameBlast.Quests
{
    /// <summary>クエスト 1 つ。メインは一覧の順に 1 つずつ始まり、頼みごとは、住人に話しかけると始まる</summary>
    [CreateAssetMenu(fileName = "Quest", menuName = "FrameBlast/クエスト")]
    public class QuestData : ScriptableObject
    {
        [Tooltip("セーブに残る名前。一度決めたら変えない")]
        [SerializeField] string id;
        [SerializeField] QuestKind kind;
        [SerializeField] string title;
        [SerializeField, TextArea(2, 4)] string summary;
        [Tooltip("頼みごとのとき、頼んでいる住人")]
        [SerializeField] ResidentData giver;
        [SerializeField] QuestStep[] steps = new QuestStep[0];

        public string Id => id;
        public QuestKind Kind => kind;
        public string Title => title;
        public string Summary => summary;
        public ResidentData Giver => giver;
        public IReadOnlyList<QuestStep> Steps => steps;
    }
}
