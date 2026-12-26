using UnityEngine;

namespace FrameBlast.Combat
{
    /// <summary>
    /// 弾だけが当たる面の目印（人は通り抜ける水面など）。Is Trigger を入れたコライダーと同じところに付ける。
    /// 弾は、ふつうの Trigger は通り抜けるが、これが付いているものには当たる。
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class ShotSurface : MonoBehaviour
    {
        /// <summary>弾が当たるコライダーか</summary>
        public static bool Stops(Collider collider) => !collider.isTrigger || collider.TryGetComponent(out ShotSurface _);
    }
}
