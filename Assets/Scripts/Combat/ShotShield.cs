using UnityEngine;

namespace FrameBlast.Combat
{
    /// <summary>撮って止めた弾のまわりの、敵の弾を受け止める面。人と、プレイヤーの写真は通り抜ける</summary>
    [RequireComponent(typeof(SphereCollider), typeof(ShotSurface))]
    public class ShotShield : MonoBehaviour
    {
        /// <summary>弾の大きさに対する、受け止める広さの倍率と、いちばん小さいときの半径（m）</summary>
        const float SizeScale = 1.2f;
        const float MinRadius = 0.7f;

        /// <summary>bounds を包む大きさで、shot に付ける</summary>
        public static ShotShield Create(Transform shot, Bounds bounds)
        {
            GameObject holder = new GameObject("Shield");
            holder.transform.position = bounds.center;
            holder.transform.SetParent(shot, true);
            SphereCollider area = holder.AddComponent<SphereCollider>();
            area.isTrigger = true;
            // 見た目の大きさにそろえる（尾の長さは入れない）
            float size = Mathf.Min(bounds.extents.x, Mathf.Min(bounds.extents.y, bounds.extents.z));
            area.radius = Mathf.Max(MinRadius, size * SizeScale) / Mathf.Max(0.01f, holder.transform.lossyScale.x);
            holder.AddComponent<ShotSurface>();
            return holder.AddComponent<ShotShield>();
        }

        public void Remove() => Destroy(gameObject);
    }
}
