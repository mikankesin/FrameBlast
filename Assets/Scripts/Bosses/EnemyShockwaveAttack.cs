using FrameBlast.Combat;
using FrameBlast.Effects;
using FrameBlast.Enemies;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Bosses
{
    /// <summary>地面をたたく攻撃。たたいた場所の近くは直撃し、そこから衝撃波が広がる</summary>
    public class EnemyShockwaveAttack : EnemyAttack
    {
        [Header("たたきつけ")]
        [Tooltip("地面をたたく時間（始まってからの秒）")]
        [SerializeField, Min(0f)] float impactTime = 1f;
        [Tooltip("たたく場所（敵から見た位置、m）")]
        [SerializeField] Vector3 impactOffset = new Vector3(0f, 0f, 2.5f);
        [Tooltip("直撃する半径（m）")]
        [SerializeField, Min(0.1f)] float impactRadius = 2f;
        [SerializeField] OneShotEffect impactEffect;
        [SerializeField, Min(0f)] float effectScale = 1f;

        [Header("衝撃波")]
        [SerializeField] ShockwaveRing wave;
        [Tooltip("続けて出す数")]
        [SerializeField, Min(1)] int waveCount = 1;
        [Tooltip("続けて出すときの間隔（秒）")]
        [SerializeField, Min(0.1f)] float waveInterval = 0.7f;
        [Tooltip("衝撃波のダメージ")]
        [SerializeField, Min(0f)] float waveDamage = 12f;

        bool hasLanded;
        int released;
        Vector3 point;

        protected override void OnBegin()
        {
            hasLanded = false;
            released = 0;
        }

        protected override void OnTick(PlayerHitReceiver target)
        {
            if (Elapsed < impactTime) return;
            if (!hasLanded)
            {
                hasLanded = true;
                point = transform.TransformPoint(impactOffset);
                EffectPlayer.PlayAt(impactEffect, point, Quaternion.identity, effectScale);
                if (Touches(target, point + Vector3.up * 0.5f, impactRadius))
                    target.ReceiveHit(new Hit(damage, Element.None, 1f, transform.forward, gameObject));
            }
            if (released >= waveCount || Elapsed < impactTime + waveInterval * released) return;
            released++;
            Instantiate(wave, point + Vector3.up * 0.05f, Quaternion.identity)
                .Release(new Hit(waveDamage, Element.None, 1f, transform.forward, gameObject));
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.2f, 0.2f, 0.8f);
            Gizmos.DrawWireSphere(transform.TransformPoint(impactOffset), impactRadius);
        }
    }
}
