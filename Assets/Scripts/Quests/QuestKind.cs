using UnityEngine;

namespace FrameBlast.Quests
{
    /// <summary>クエストの種類。並び順はデータに残るので、足すときは最後に足す</summary>
    public enum QuestKind
    {
        [InspectorName("メイン（物語）")] Main,
        [InspectorName("住人の頼みごと")] Request,
    }
}
