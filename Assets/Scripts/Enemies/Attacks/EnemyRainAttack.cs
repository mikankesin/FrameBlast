using FrameBlast.Combat;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Enemies
{
    /// <summary>
    /// 時間差の雨。相手のまわりに予告の輪が次々に出て、少しあとに、そこへ弾が落ちてくる。
    /// 走り抜ければよけられる。落ちてくる弾は、撮ったり止めたりできる。
    /// </summary>
    public class EnemyRainAttack : EnemyGroundAttack
    {
        [Header("雨")]
        [Tooltip("落とす弾。属性ごとに変えるときは、体の属性に合うものを Element Drops に入れる")]
        [SerializeField] Projectile drop;
        [SerializeField] ElementShot[] elementDrops = new ElementShot[0];
        [Tooltip("最初の予告を出す時間（始まってからの秒）")]
        [SerializeField, Min(0f)] float startTime = 0.5f;
        [Tooltip("落とす数")]
        [SerializeField, Min(1)] int count = 6;
        [Tooltip("次の予告を出すまでの間隔（秒）")]
        [SerializeField, Min(0.02f)] float interval = 0.28f;
        [Tooltip("予告が出てから、落ちるまでの時間（秒）")]
        [SerializeField, Min(0.2f)] float warnTime = 1.1f;
        [Tooltip("相手のまわりに散らばる広さ（m）")]
        [SerializeField, Min(0f)] float spread = 5f;
        [Tooltip("何発ごとに、相手の足元をねらうか")]
        [SerializeField, Min(1)] int aimEvery = 3;
        [Tooltip("落ちてくる高さ（m）。天井があれば、そこから落ちる")]
        [SerializeField, Min(1f)] float height = 11f;
        [Tooltip("落ちたところの、当たる広さ（半径、m）")]
        [SerializeField, Min(0.1f)] float hitRadius = 1.4f;

        int dropped;

        protected override void OnBegin()
        {
            base.OnBegin();
            dropped = 0;
        }

        protected override void OnTick(PlayerHitReceiver target)
        {
            if (dropped >= count || Elapsed < startTime + interval * dropped) return;
            Vector3 center = target != null ? target.transform.position : transform.position + transform.forward * 5f;
            Vector2 offset = dropped % aimEvery == 0 ? Vector2.zero : Random.insideUnitCircle.normalized * Random.Range(hitRadius, spread);
            dropped++;
            Vector3 point = OnGround(center + new Vector3(offset.x, 0f, offset.y));
            RainDrop.Create(point, new RainDrop.Setup
            {
                Shot = ElementShot.Pick(elementDrops, Element, drop),
                Marker = Marker,
                Color = WarningColor,
                Hit = CreateHit(Vector3.down),
                Shooter = transform,
                Height = height,
                Radius = hitRadius,
                Time = warnTime,
                Burst = place => Burst(place),
            });
        }
    }
}
