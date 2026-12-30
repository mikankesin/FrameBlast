using System.Collections.Generic;
using FrameBlast.Audio;
using FrameBlast.Combat;
using FrameBlast.Effects;
using UnityEngine;

namespace FrameBlast.Skills
{
    /// <summary>弧を描いて飛ぶ玉。何かに当たると爆発して、周りの敵全部に当たる</summary>
    public class SkillBurstOrb : SkillEffect
    {
        [Header("飛ぶ")]
        [Tooltip("横に飛ぶ速さ（m/秒）")]
        [SerializeField, Min(1f)] float speed = 16f;
        [Tooltip("届く距離（m）")]
        [SerializeField, Min(1f)] float maxRange = 25f;
        [Tooltip("飛んでいる間の重力（m/秒²）")]
        [SerializeField, Min(0f)] float gravity = 14f;
        [Tooltip("飛んでいる玉の、当たる広さ（半径、m）")]
        [SerializeField, Min(0.05f)] float orbRadius = 0.35f;
        [Tooltip("何にも当たらないときに爆発するまでの時間（秒）")]
        [SerializeField, Min(0.1f)] float lifetime = 3f;

        [Header("爆発")]
        [Tooltip("爆発の広さ（半径、m）")]
        [SerializeField, Min(0.1f)] float blastRadius = 4f;
        [Tooltip("爆発の見た目が消えるまでの時間（秒）")]
        [SerializeField, Min(0.1f)] float blastDuration = 0.55f;
        [Tooltip("爆発の広がりを見せる球の濃さ。濃いと、中の炎や敵が見えにくくなる")]
        [SerializeField, Range(0f, 1f)] float blastOpacity = 0.35f;

        [Header("参照")]
        [Tooltip("飛んでいる間の見た目")]
        [SerializeField] GameObject orbVisual;
        [Tooltip("爆発の見た目（半径 1 m の球）")]
        [SerializeField] Transform blastVisual;
        [Tooltip("爆発したときに出すもの")]
        [SerializeField] OneShotEffect blastEffect;
        [Tooltip("爆発した下の地面に出すもの")]
        [SerializeField] OneShotEffect groundEffect;
        [Tooltip("爆発に重ねる、属性のエフェクトの大きさの倍率")]
        [SerializeField, Min(0f)] float elementScale = 2.4f;
        [Tooltip("爆発した音")]
        [SerializeField] SoundData blastSound;

        static readonly RaycastHit[] hits = new RaycastHit[16];

        Vector3 velocity;
        float age;
        bool hasBurst;

        protected override void OnPlay()
        {
            blastVisual.gameObject.SetActive(false);

            Vector3 to = Vector3.ClampMagnitude(Cast.AimPoint - transform.position, maxRange);
            float flight = Mathf.Max(0.25f, to.magnitude / speed);
            velocity = to / flight + Vector3.up * (gravity * flight * 0.5f);
        }

        void Update()
        {
            age += Time.deltaTime;
            if (hasBurst)
            {
                UpdateBlast();
                return;
            }

            velocity += Vector3.down * (gravity * Time.deltaTime);
            Vector3 step = velocity * Time.deltaTime;
            if (TryFindHit(step, out Vector3 point))
            {
                transform.position = point;
                Burst();
                return;
            }
            transform.position += step;
            if (age >= lifetime) Burst();
        }

        bool TryFindHit(Vector3 step, out Vector3 point)
        {
            point = transform.position;
            float nearest = float.MaxValue;
            int count = Physics.SphereCastNonAlloc(transform.position, orbRadius, step.normalized, hits, step.magnitude, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                if (hits[i].transform.IsChildOf(Cast.Caster) || hits[i].distance >= nearest) continue;
                nearest = hits[i].distance;
                // 始めから重なっているときは、当たった位置が取れないので、今の位置で爆発する
                if (nearest > 0f) point = transform.position + step.normalized * nearest;
            }
            return nearest < float.MaxValue;
        }

        void Burst()
        {
            hasBurst = true;
            age = 0f;
            orbVisual.SetActive(false);
            blastVisual.gameObject.SetActive(true);
            blastVisual.localScale = Vector3.zero;
            SoundPlayer.PlayAt(blastSound, transform.position);
            PlayEffect(blastEffect, transform.position, Quaternion.identity, Reach);
            PlayGroundEffect(groundEffect, transform.position, Reach);
            PlayElementBurst(transform.position + Vector3.up * 0.5f, elementScale * Reach);
            HitInSphere(transform.position, blastRadius * Reach, new HashSet<CombatTarget>());
        }

        void UpdateBlast()
        {
            float t = age / blastDuration;
            // 勢いよく広がって、ゆっくり止まる
            float grow = 1f - Mathf.Pow(1f - Mathf.Clamp01(t * 1.4f), 3f);
            blastVisual.localScale = Vector3.one * (blastRadius * Reach * grow);
            SetIntensity(blastOpacity * Mathf.Clamp01(1f - t));
            if (t >= 1f) Destroy(gameObject, 0.6f);
        }
    }
}
