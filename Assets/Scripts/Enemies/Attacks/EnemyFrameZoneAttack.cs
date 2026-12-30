using System.Collections.Generic;
using FrameBlast.Combat;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Enemies
{
    /// <summary>
    /// 時限フレーム爆破。地面に写真の枠が出て、少しあとに、枠の内側が弾ける。枠の外へ出ればよけられる。
    /// Safe Inside にすると逆になり、まわり全部が弾けて、枠の中だけが安全になる。
    /// </summary>
    public class EnemyFrameZoneAttack : EnemyGroundAttack
    {
        [Header("写真の枠")]
        [SerializeField] FrameZone zone;
        [Tooltip("最初の枠が出る時間（始まってからの秒）")]
        [SerializeField, Min(0f)] float startTime = 0.4f;
        [Tooltip("出す枠の数と、続けて出すときの間隔（秒）")]
        [SerializeField, Min(1)] int count = 3;
        [SerializeField, Min(0f)] float interval = 0.45f;
        [Tooltip("枠が出てから、弾けるまでの時間（秒）")]
        [SerializeField, Min(0.3f)] float warnTime = 1.4f;
        [Tooltip("枠の大きさの範囲（縦、m）と、横 ÷ 縦")]
        [SerializeField] Vector2 sizes = new Vector2(3.5f, 5f);
        [SerializeField, Min(0.2f)] float aspect = 1.4f;
        [Tooltip("2 つ目からの枠を、相手からずらす距離（m）")]
        [SerializeField, Min(0f)] float spread = 4f;

        [Header("逆の枠")]
        [Tooltip("枠の中を安全にするか")]
        [SerializeField] bool safeInside;
        [Tooltip("逆の枠のとき、まわりが弾ける広さ（半径、m）")]
        [SerializeField, Min(1f)] float dangerRadius = 16f;
        [Tooltip("逆の枠を、相手からどれだけ離して出すか（m）")]
        [SerializeField] Vector2 safeDistance = new Vector2(4f, 6.5f);

        readonly List<FrameZone> zones = new List<FrameZone>();
        int shown;

        protected override void OnBegin()
        {
            base.OnBegin();
            zones.Clear();
            shown = 0;
        }

        protected override void OnCancel()
        {
            base.OnCancel();
            foreach (FrameZone frame in zones) if (frame != null) frame.Cancel();
            zones.Clear();
        }

        protected override void OnTick(PlayerHitReceiver target)
        {
            if (shown >= count || Elapsed < startTime + interval * shown || target == null) return;
            bool isFirst = shown == 0;
            shown++;

            Vector3 player = target.transform.position;
            float height = Random.Range(sizes.x, sizes.y);
            Vector3 point = player;
            if (safeInside) point = SafePoint(player);
            else if (!isFirst)
            {
                Vector2 offset = Random.insideUnitCircle.normalized * Random.Range(spread * 0.4f, spread);
                point += new Vector3(offset.x, 0f, offset.y);
            }

            float yaw = Quaternion.LookRotation(Flat(player - transform.position) + transform.forward * 0.01f).eulerAngles.y;
            FrameZone frame = Instantiate(zone);
            zones.Add(frame);
            frame.Show(OnGround(point), Quaternion.Euler(0f, yaw + (safeInside ? 0f : Random.Range(-25f, 25f)), 0f), new Vector2(height * aspect, height), warnTime, CreateHit(Vector3.up), WarningColor, safeInside ? dangerRadius : 0f, transform.position, Burst);
        }

        /// <summary>歩いて行ける、安全な枠の場所を選ぶ。壁の向こうは避ける</summary>
        Vector3 SafePoint(Vector3 player)
        {
            for (int i = 0; i < 8; i++)
            {
                Vector3 direction = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward;
                Vector3 point = player + direction * Random.Range(safeDistance.x, safeDistance.y);
                Vector3 beyond = point + direction * sizes.y * 0.5f;
                if (Flat(point - transform.position).magnitude > dangerRadius * 0.8f || Flat(point - transform.position).magnitude < 4f) continue;
                if (!GroundProbe.IsBlocked(player + Vector3.up, beyond + Vector3.up)) return point;
            }
            return player;
        }
    }
}
