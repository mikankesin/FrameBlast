using FrameBlast.Combat;
using FrameBlast.Effects;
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
        [Tooltip("弾の属性")]
        [SerializeField] Element element = Element.None;
        [Tooltip("1 回の攻撃で撃つ数")]
        [SerializeField, Min(1)] int shotCount = 1;
        [Tooltip("続けて撃つときの間隔（秒）")]
        [SerializeField, Min(0f)] float shotInterval = 0.3f;

        [Tooltip("1 度に横に並べて撃つ数。2 以上なら扇の形に広がる")]
        [SerializeField, Min(1)] int fanCount = 1;
        [Tooltip("となりの弾との角度（度）")]
        [SerializeField, Min(0f)] float fanStep = 12f;

        [Header("見た目")]
        [Tooltip("撃つ前の溜め（muzzle の子に、消した状態で置いたもの）。空なら出さない")]
        [SerializeField] ChargeEffect chargeEffect;
        [Tooltip("撃った瞬間に、口元に出すエフェクト。空なら出さない")]
        [SerializeField] OneShotEffect muzzleEffect;

        int firedCount;

        protected override void OnBegin()
        {
            firedCount = 0;
            if (chargeEffect != null) chargeEffect.Play(fireTime);
        }

        protected override void OnCancel()
        {
            if (chargeEffect != null) chargeEffect.Stop();
        }

        protected override void OnTick(PlayerHitReceiver target)
        {
            if (chargeEffect != null && target != null) chargeEffect.AimAt(target.AimPoint);
            if (Elapsed < fireTime + shotInterval * firedCount) return;
            // 相手がいなくなって撃たないときも、溜めは残さない
            if (chargeEffect != null) chargeEffect.Stop();
            if (target == null || firedCount >= shotCount) return;
            firedCount++;

            Vector3 direction = target.AimPoint - muzzle.position;
            EffectPlayer.PlayAt(muzzleEffect, muzzle.position, Quaternion.LookRotation(direction));
            for (int i = 0; i < fanCount; i++)
                Fire(Quaternion.AngleAxis((i - (fanCount - 1) * 0.5f) * fanStep, Vector3.up) * direction);

            // 続けて撃つときは、次の弾もすぐに溜め始める
            if (chargeEffect != null && firedCount < shotCount) chargeEffect.Play(shotInterval);
        }

        void Fire(Vector3 direction)
        {
            Projectile shot = Instantiate(projectile, muzzle.position, Quaternion.LookRotation(direction));
            shot.Launch(new Hit(damage, MonsterElementField.For(element), 1f, direction.normalized, gameObject), direction, null, transform);
        }
    }
}
