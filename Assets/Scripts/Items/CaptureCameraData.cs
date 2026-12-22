using UnityEngine;

namespace FrameBlast.Items
{
    /// <summary>使い捨てカメラ。1 つで 1 回だけ撮れて、弱らせたモンスターを捕まえられる（CaptureCamera が使う）</summary>
    [CreateAssetMenu(fileName = "CaptureCamera", menuName = "FrameBlast/使い捨てカメラ")]
    public class CaptureCameraData : StackableItemData
    {
    }
}
