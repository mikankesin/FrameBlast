using FrameBlast.Combat;
using FrameBlast.Effects;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Enemies
{
    /// <summary>
    /// 弧軌道ブーメラン。大きく曲がりながら相手を通り過ぎ、背中側から戻ってくる。行きと帰りの 2 回よける。
    /// 飛んでいる間に撮ると、「回る」動きが写る。
    /// </summary>
    public class EnemyBoomerangAttack : EnemyAttack
    {
        [Header("ブーメラン")]
        [SerializeField] Projectile projectile;
        [Tooltip("出る位置")]
        [SerializeField] Transform muzzle;
        [Tooltip("投げる時間（始まってからの秒）")]
        [SerializeField, Min(0f)] float fireTime = 0.5f;
        [Tooltip("投げる数と、続けて投げるときの間隔（秒）")]
        [SerializeField, Min(1)] int count = 1;
        [SerializeField, Min(0f)] float interval = 0.3f;
        [Tooltip("左右 1 つずつを、同時に投げるか")]
        [SerializeField] bool bothSides;
        [Tooltip("飛ぶ速さ（m/秒）")]
        [SerializeField, Min(1f)] float speed = 13f;
        [Tooltip("相手を通り過ぎる距離と、横にふくらむ幅（m）")]
        [SerializeField] Vector2 overshoot = new Vector2(6f, 5f);
        [SerializeField] Element element = Element.None;
        [Tooltip("投げる前の溜め。空なら出さない")]
        [SerializeField] ChargeEffect chargeEffect;

        int thrown;

        protected override void OnBegin()
        {
            thrown = 0;
            if (chargeEffect != null) chargeEffect.Play(fireTime);
        }

        protected override void OnCancel()
        {
            if (chargeEffect != null) chargeEffect.Stop();
        }

        protected override void OnTick(PlayerHitReceiver target)
        {
            if (Elapsed < fireTime + interval * thrown) return;
            if (chargeEffect != null) chargeEffect.Stop();
            if (target == null || thrown >= count) return;
            float side = thrown % 2 == 0 ? 1f : -1f;
            thrown++;
            Throw(target, side);
            if (bothSides) Throw(target, -side);
        }

        void Throw(PlayerHitReceiver target, float side)
        {
            Vector3 direction = target.AimPoint - muzzle.position;
            Projectile shot = Instantiate(projectile, muzzle.position, Quaternion.LookRotation(direction));
            BoomerangPath path = new BoomerangPath(muzzle, target.transform, target.AimPoint - target.transform.position, side, speed, overshoot);
            path.Returned += shot.Vanish;
            shot.Launch(new Hit(damage, element, 1f, direction.normalized, gameObject), direction, null, transform, path);
        }
    }
}
