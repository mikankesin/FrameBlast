using System.Collections.Generic;
using FrameBlast.Audio;
using FrameBlast.Combat;
using FrameBlast.Effects;
using UnityEngine;

namespace FrameBlast.Skills
{
    /// <summary>狙った場所に宝箱のわなを置く。敵が近づくと口を開けてかみつき、まわりの敵にも当たる</summary>
    public class SkillTrap : SkillEffect
    {
        [Header("置く")]
        [Tooltip("届く距離（m）")]
        [SerializeField, Min(1f)] float maxRange = 12f;
        [Tooltip("置いてから、敵に反応するようになるまでの時間（秒）")]
        [SerializeField, Min(0f)] float armTime = 0.4f;
        [Tooltip("敵が来ないときに消えるまでの時間（秒）")]
        [SerializeField, Min(0.1f)] float lifetime = 15f;

        [Header("かみつく")]
        [Tooltip("敵がこの距離より近づいたら、かみつく（m）")]
        [SerializeField, Min(0.1f)] float triggerRadius = 2.6f;
        [Tooltip("当たる範囲の半径（m）")]
        [SerializeField, Min(0.1f)] float biteRadius = 3.2f;
        [Tooltip("かみつき始めてから、当たるまでの時間（秒）")]
        [SerializeField, Min(0f)] float biteDelay = 0.3f;
        [Tooltip("かみついたあと、消え始めるまでの時間（秒）")]
        [SerializeField, Min(0f)] float lingerTime = 0.6f;

        [Header("参照")]
        [SerializeField] Animator animator;
        [Tooltip("かみつく動きの状態の名前")]
        [SerializeField] string biteState = "Bite";
        [Tooltip("かみついたときの光（半径 1 m の球）")]
        [SerializeField] Transform flash;
        [SerializeField] ParticleSystem sparks;
        [Tooltip("置いたときに、地面に出すもの")]
        [SerializeField] OneShotEffect placeEffect;
        [Tooltip("かみついたときに、地面に出すもの")]
        [SerializeField] OneShotEffect biteEffect;
        [Tooltip("かみついた音")]
        [SerializeField] SoundData biteSound;

        /// <summary>出てくるとき・消えるときに、大きさを変える時間（秒）</summary>
        const float ScaleTime = 0.2f;

        enum Phase { Waiting, Biting, Bitten, Leaving }

        Phase phase;
        float age;
        Vector3 fullScale;

        protected override void OnPlay()
        {
            Vector3 origin = Cast.Caster.position;
            Vector3 offset = Vector3.ClampMagnitude(Flat(Cast.AimPoint - origin), maxRange);
            Vector3 position = origin + offset;
            position.y = Cast.AimPoint.y;
            if (TryFindGround(position, out float ground)) position.y = ground;
            // 口がプレイヤーの反対（敵が来る側）を向くように置く
            Vector3 forward = offset.sqrMagnitude > 0.01f ? offset : Cast.Caster.forward;
            transform.SetPositionAndRotation(position, Quaternion.LookRotation(forward));

            fullScale = animator.transform.localScale * Reach;
            animator.transform.localScale = Vector3.zero;
            flash.gameObject.SetActive(false);
            PlayGroundEffect(placeEffect, position, 0.7f);
        }

        void Update()
        {
            age += Time.deltaTime;
            switch (phase)
            {
                case Phase.Waiting:
                    animator.transform.localScale = fullScale * Mathf.Clamp01(age / ScaleTime);
                    CombatTarget victim = age >= armTime ? FindVictim() : null;
                    if (victim != null) StartBite(victim);
                    else if (age >= lifetime) Enter(Phase.Leaving);
                    break;

                case Phase.Biting:
                    if (age >= biteDelay) Bite();
                    break;

                case Phase.Bitten:
                    float t = Mathf.Clamp01(age / lingerTime);
                    flash.localScale = Vector3.one * (biteRadius * Reach * (1f - Mathf.Pow(1f - t, 3f)));
                    SetIntensity(1f - t);
                    if (t >= 1f) Enter(Phase.Leaving);
                    break;

                case Phase.Leaving:
                    animator.transform.localScale = fullScale * Mathf.Clamp01(1f - age / ScaleTime);
                    if (age >= ScaleTime) Destroy(gameObject);
                    break;
            }
        }

        void Enter(Phase next)
        {
            phase = next;
            age = 0f;
        }

        /// <summary>反応する距離にいる敵のうち、いちばん近いもの</summary>
        CombatTarget FindVictim()
        {
            CombatTarget nearest = null;
            float best = triggerRadius * Reach;
            foreach (CombatTarget target in CombatTarget.Active)
            {
                float distance = Vector3.Distance(target.transform.position, transform.position);
                if (distance > best) continue;
                best = distance;
                nearest = target;
            }
            return nearest;
        }

        void StartBite(CombatTarget victim)
        {
            Vector3 to = Flat(victim.transform.position - transform.position);
            if (to.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(to);
            animator.transform.localScale = fullScale;
            animator.CrossFadeInFixedTime(biteState, 0.05f);
            Enter(Phase.Biting);
        }

        void Bite()
        {
            flash.gameObject.SetActive(true);
            flash.localScale = Vector3.zero;
            if (sparks != null) sparks.Play();
            SoundPlayer.PlayAt(biteSound, transform.position);
            PlayGroundEffect(biteEffect, transform.position, 0.8f);
            HitInSphere(transform.position + Vector3.up * 0.7f, biteRadius * Reach, new HashSet<CombatTarget>());
            Enter(Phase.Bitten);
        }
    }
}
