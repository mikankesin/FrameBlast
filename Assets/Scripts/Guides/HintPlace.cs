using UnityEngine;

namespace FrameBlast.Guides
{
    /// <summary>操作の案内を、何のそばに出すか。並び順はデータに残るので、足すときは最後に足す</summary>
    public enum HintPlace
    {
        [InspectorName("プレイヤーの横")] Player,
        [InspectorName("置いた場所")] Here,
        [InspectorName("近くに落ちているアイテム")] Item,
        [InspectorName("近くの敵")] Enemy,
    }
}
