using System.Collections.Generic;
using FrameBlast.Combat;
using UnityEngine;

namespace FrameBlast.Skills
{
    /// <summary>地面をはって前に進み、広がっていく波。通ったところの敵全部に当たる</summary>
    public class SkillWave : SkillEffect
    {
        [Header("進む")]
        [Tooltip("波が進む速さ（m/秒）")]
        [SerializeField, Min(0.1f)] float speed = 13f;
        [Tooltip("届く距離（m）")]
        [SerializeField, Min(1f)] float range = 14f;
        [Tooltip("始めの横幅の半分（m）")]
        [SerializeField, Min(0.1f)] float startHalfWidth = 1.2f;
        [Tooltip("届ききったときの横幅の半分（m）")]
        [SerializeField, Min(0.1f)] float endHalfWidth = 4.5f;
        [Tooltip("波の、当たる高さ（m）")]
        [SerializeField, Min(0.1f)] float height = 1.8f;
        [Tooltip("消えるのにかかる距離（m、届く距離の終わりのところ）")]
        [SerializeField, Min(0.1f)] float fadeDistance = 3.5f;

        [Header("参照")]
        [Tooltip("波の見た目（横幅の半分 1 m・高さ 1 m）")]
        [SerializeField] Transform visual;

        static readonly Collider[] overlaps = new Collider[64];

        readonly HashSet<CombatTarget> struck = new HashSet<CombatTarget>();
        Vector3 direction;
        float travelled;

        protected override void OnPlay()
        {
            direction = Flat(Cast.AimPoint - Cast.Caster.position);
            direction = direction.sqrMagnitude > 0.01f ? direction.normalized : Cast.Caster.forward;
            transform.SetPositionAndRotation(Cast.Caster.position + direction * 0.8f, Quaternion.LookRotation(direction));
            UpdateShape();
        }

        void Update()
        {
            float step = speed * Time.deltaTime;
            travelled += step;
            if (travelled >= range)
            {
                Destroy(gameObject);
                return;
            }

            transform.position += direction * step;
            FollowGround();
            UpdateShape();
            Strike(step);
        }

        float HalfWidth => Mathf.Lerp(startHalfWidth, endHalfWidth, travelled / range) * Reach;
        float Height => height * Reach;

        void UpdateShape()
        {
            // 出始めに、下から盛り上がる
            float rise = Mathf.Clamp01(travelled / 1.5f + 0.2f);
            visual.localScale = new Vector3(HalfWidth, Height * rise, HalfWidth);
            SetIntensity(Mathf.Clamp01((range - travelled) / fadeDistance));
        }

        void FollowGround()
        {
            if (!TryFindGround(transform.position, out float ground)) return;
            Vector3 position = transform.position;
            position.y = Mathf.MoveTowards(position.y, ground, speed * Time.deltaTime);
            transform.position = position;
        }

        void Strike(float step)
        {
            Vector3 half = new Vector3(HalfWidth, Height * 0.5f, 0.5f + step);
            int count = Physics.OverlapBoxNonAlloc(transform.position + Vector3.up * half.y, half, overlaps, transform.rotation, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                CombatTarget target = overlaps[i].GetComponentInParent<CombatTarget>();
                if (target != null && struck.Add(target)) HitTarget(target, NearestPoint(overlaps[i], transform.position + Vector3.up * half.y), direction);
            }
        }
    }
}
