using UnityEngine;

namespace FrameBlast.Quests
{
    /// <summary>クエストの目的 1 つで、することの種類。並び順はデータに残るので、足すときは最後に足す</summary>
    public enum QuestGoal
    {
        [InspectorName("場所（place）に行く")] Reach,
        [InspectorName("住人の誰かと話す")] Talk,
        [InspectorName("能力（ability）を手に入れる")] Ability,
        [InspectorName("ダンジョン（key）をクリアする")] ClearDungeon,
        [InspectorName("物語の場面（key）を見る")] SeeMovie,
        [InspectorName("頼まれた写真を撮る")] TakePhoto,
        [InspectorName("写真を渡す")] GivePhoto,
        [InspectorName("住人の話（key）を聞く")] Hear,
    }
}
