using FrameBlast.Combat;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Enemies
{
    /// <summary>
    /// 弾を撃つ攻撃。弾のプレハブに PhotoSubject を付けておくと、
    /// 飛んでいる間に写真に撮れて、プレイヤーが撃ち返せる。
    /// </summary>
    public class EnemyShootAttack : EnemyAttack
    {
        [Header("弾")]
        [SerializeField] Projectile projectile;
        [Tooltip("弾が出る位置")]
        [SerializeField] Transform muzzle;
        [Tooltip("弾を出す時間（始まってからの秒）")]
        [SerializeField, Min(0f)] float fireTime = 0.4f;
        [SerializeField] Element element = Element.None;
        [Tooltip("1 回の攻撃で撃つ数")]
        [SerializeField, Min(1)] int shotCount = 1;
        [Tooltip("続けて撃つときの間隔（秒）")]
        [SerializeField, Min(0f)] float shotInterval = 0.3f;

        int firedCount;

        protected override void OnBegin()
        {
            firedCount = 0;
        }

        protected override void OnTick(PlayerHitReceiver target)
        {
            if (target == null || firedCount >= shotCount || Elapsed < fireTime + shotInterval * firedCount) return;
            firedCount++;

            Vector3 direction = target.AimPoint - muzzle.position;
            Projectile shot = Instantiate(projectile, muzzle.position, Quaternion.LookRotation(direction));
            shot.Launch(new Hit(damage, element, 1f, direction.normalized, gameObject), direction, null, transform);
        }
    }
}
