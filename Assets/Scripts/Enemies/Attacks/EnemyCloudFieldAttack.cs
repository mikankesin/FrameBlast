using System.Collections.Generic;
using FrameBlast.Combat;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Enemies
{
    /// <summary>
    /// 属性の雲。相手の足元とそのまわりに予告の輪が出て、少しあとに、しばらく残る雲がわく。雲のない所へ動いてよける。
    /// 残っている雲は、その属性の写真に撮れる。
    /// </summary>
    public class EnemyCloudFieldAttack : EnemyGroundAttack
    {
        [Header("雲")]
        [Tooltip("雲。体の属性に合うものを使う。なければ先頭")]
        [SerializeField] ElementCloud[] clouds = new ElementCloud[0];
        [Tooltip("最初の予告を出す時間（始まってからの秒）")]
        [SerializeField, Min(0f)] float startTime = 0.5f;
        [SerializeField, Min(1)] int count = 3;
        [Tooltip("次の予告を出すまでの間隔（秒）")]
        [SerializeField, Min(0f)] float interval = 0.25f;
        [Tooltip("予告が出てから、雲がわくまでの時間（秒）。全部わき終わるまで、攻撃の長さ（Duration）を取る")]
        [SerializeField, Min(0.2f)] float warnTime = 1.1f;
        [Tooltip("2 つ目からを置く、相手からの距離の範囲（m）")]
        [SerializeField] Vector2 spread = new Vector2(4f, 7f);
        [Tooltip("雲が出る高さ（地面から、m）")]
        [SerializeField, Min(0f)] float height = 0.7f;

        readonly Queue<KeyValuePair<float, Vector3>> places = new Queue<KeyValuePair<float, Vector3>>();
        int warned;

        protected override void OnBegin()
        {
            base.OnBegin();
            places.Clear();
            warned = 0;
        }

        protected override void OnTick(PlayerHitReceiver target)
        {
            LingeringCloud cloud = ElementCloud.Pick(clouds, Element);
            while (warned < count && Elapsed >= startTime + interval * warned) Warn(cloud, target);
            while (places.Count > 0 && Elapsed >= places.Peek().Key)
            {
                Vector3 point = places.Dequeue().Value;
                Instantiate(cloud, point + Vector3.up * height, Quaternion.identity).Release(CreateHit(Vector3.zero), true);
                Burst(point);
            }
        }

        void Warn(LingeringCloud cloud, PlayerHitReceiver target)
        {
            Vector3 center = target != null ? target.transform.position : transform.position + transform.forward * 5f;
            // 1 つ目は足元、あとは逃げ道をふさぐように、まわりへ散らす
            Vector3 offset = warned == 0 ? Vector3.zero : Quaternion.Euler(0f, 360f / Mathf.Max(1, count - 1) * warned + Random.Range(-35f, 35f), 0f) * Vector3.forward * Random.Range(spread.x, spread.y);
            warned++;
            // 壁の向こうには出さない
            if (offset != Vector3.zero && GroundProbe.IsBlocked(center + Vector3.up, center + offset + Vector3.up)) return;
            Vector3 point = OnGround(center + offset);
            AddMarker().ShowSector(point, Quaternion.identity, 0f, cloud.Radius, 360f, WarningColor, warnTime, 0.05f);
            places.Enqueue(new KeyValuePair<float, Vector3>(Elapsed + warnTime, point));
        }

        protected override void OnCancel()
        {
            base.OnCancel();
            places.Clear();
        }
    }
}
