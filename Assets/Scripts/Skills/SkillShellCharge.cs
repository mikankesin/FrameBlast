using System.Collections.Generic;
using FrameBlast.Combat;
using FrameBlast.Effects;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Skills
{
    /// <summary>
    /// 甲羅に入って、回りながら突進する。通ったところの敵全部に当たる。
    /// 突進している間、プレイヤーは攻撃を受けず、敵をすり抜ける。
    /// </summary>
    public class SkillShellCharge : SkillEffect
    {
        [Header("突進")]
        [Tooltip("突進する距離（m）")]
        [SerializeField, Min(0.1f)] float distance = 10f;
        [Tooltip("突進にかかる時間（秒）")]
        [SerializeField, Min(0.05f)] float duration = 0.75f;
        [Tooltip("当たる広さ（半径、m）")]
        [SerializeField, Min(0.1f)] float hitRadius = 1.6f;
        [Tooltip("すり抜けるレイヤー（敵）")]
        [SerializeField] LayerMask passThrough;

        [Header("見た目")]
        [Tooltip("回す甲羅")]
        [SerializeField] Transform shell;
        [Tooltip("回る速さ（度/秒）")]
        [SerializeField] float spinSpeed = 1500f;
        [Tooltip("終わったあと、残った光が消えるまでの時間（秒）")]
        [SerializeField, Min(0f)] float lingerTime = 0.5f;
        [Tooltip("突進の始まりと終わりに、地面に出すもの")]
        [SerializeField] OneShotEffect groundEffect;

        readonly HashSet<CombatTarget> struck = new HashSet<CombatTarget>();
        static readonly Collider[] ahead = new Collider[32];

        readonly HashSet<Collider> passed = new HashSet<Collider>();
        readonly List<Renderer> hidden = new List<Renderer>();
        PlayerMovement movement;
        CharacterController body;
        float radius;
        bool isCharging;

        public override bool IsBusy => isCharging;

        protected override void OnPlay()
        {
            movement = Cast.Caster.GetComponent<PlayerMovement>();
            body = Cast.Caster.GetComponent<CharacterController>();
            foreach (Renderer r in Cast.Caster.GetComponentsInChildren<Renderer>())
            {
                if (!r.enabled) continue;
                r.enabled = false;
                hidden.Add(r);
            }

            isCharging = true;
            radius = hitRadius * Reach;
            shell.localScale *= Reach;
            PassThroughEnemies();
            movement.StartCharge(Cast.AimPoint - Cast.Caster.position, distance, duration);
            Follow();
            PlayGroundEffect(groundEffect, transform.position, 0.6f);
        }

        // プレイヤーが動いたあとの位置に合わせる
        void LateUpdate()
        {
            if (!isCharging) return;
            Follow();
            shell.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.Self);
            HitInSphere(Cast.Caster.position + Vector3.up * 0.7f, radius, struck);
            if (movement.IsCharging) PassThroughEnemies();
            else Finish();
        }

        /// <summary>次のフレームで届くところにいる敵と、ぶつからないようにする</summary>
        void PassThroughEnemies()
        {
            float reach = radius + distance / duration * Time.maximumDeltaTime;
            int count = Physics.OverlapSphereNonAlloc(Cast.Caster.position, reach, ahead, passThrough, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
                if (passed.Add(ahead[i])) Physics.IgnoreCollision(body, ahead[i], true);
        }

        void Follow()
        {
            transform.position = Cast.Caster.position;
        }

        void Finish()
        {
            Restore();
            PlayGroundEffect(groundEffect, transform.position, 0.7f);
            shell.gameObject.SetActive(false);
            Destroy(gameObject, lingerTime);
        }

        void OnDestroy() => Restore();

        void Restore()
        {
            if (!isCharging) return;
            isCharging = false;
            foreach (Renderer r in hidden) if (r != null) r.enabled = true;
            hidden.Clear();
            foreach (Collider other in passed)
                if (body != null && other != null) Physics.IgnoreCollision(body, other, false);
            passed.Clear();
        }
    }
}
