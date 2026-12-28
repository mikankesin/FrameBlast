using UnityEngine;

namespace FrameBlast.Bestiary
{
    /// <summary>図鑑の条件の種類（どう撮るか）。データに番号で残るので、足すときは最後に足す</summary>
    public enum PhotoGoalKind
    {
        [InspectorName("正面から")] Front,
        [InspectorName("後ろから")] Back,
        [InspectorName("横から（左右どちらでも）")] Side,
        [InspectorName("上から見下ろす")] Above,
        [InspectorName("下から見上げる")] Below,
        [InspectorName("大きく写す")] Close,
        [InspectorName("攻撃を撮る")] Attack,
    }
}
