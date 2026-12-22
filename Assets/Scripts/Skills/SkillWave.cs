using System.Collections.Generic;
using FrameBlast.Combat;
using UnityEngine;

namespace FrameBlast.Skills
{
    /// <summary>地面をはって前に進み、広がっていく波。通ったところの敵全部に当たる</summary>
    public class SkillWave : SkillEffect
    {
        [Header("進む")]
        [SerializeField, Min(0.1f)] float speed = 13f;
        [Tooltip("届く距離（m）")]
        [SerializeField, Min(1f)] float range = 14f;
        [Tooltip("始めの横幅の半分（m）")]
        [SerializeField, Min(0.1f)] float startHalfWidth = 1.2f;
        [Tooltip("届ききったときの横幅の半分（m）")]
        [SerializeField, Min(0.1f)] float endHalfWidth = 4.5f;
        [SerializeField, Min(0.1f)] float height = 1.8f;
        [Tooltip("消えるのにかかる距離（m、届く距離の終わりのところ）")]
        [SerializeField, Min(0.1f)] float fadeDistance = 3.5f;

        [Header("参照")]
        [Tooltip("波の見た目（横幅の半分 1 m・高さ 1 m）")]
        [SerializeField] Transform visual;

        static readonly Collider[] overlaps = new Collider[64];
        static readonly RaycastHit[] groundHits = new RaycastHit[16];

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

        float HalfWidth => Mathf.Lerp(startHalfWidth, endHalfWidth, travelled / range);

        void UpdateShape()
        {
            // 出始めに、下から盛り上がる
            float rise = Mathf.Clamp01(travelled / 1.5f + 0.2f);
            visual.localScale = new Vector3(HalfWidth, height * rise, HalfWidth);
            SetIntensity(Mathf.Clamp01((range - travelled) / fadeDistance));
        }

        void FollowGround()
        {
            int count = Physics.RaycastNonAlloc(transform.position + Vector3.up * 2f, Vector3.down, groundHits, 6f, ~0, QueryTriggerInteraction.Ignore);
            float best = float.NegativeInfinity;
            for (int i = 0; i < count; i++)
                if (IsObstacle(groundHits[i].collider)) best = Mathf.Max(best, groundHits[i].point.y);
            if (float.IsNegativeInfinity(best)) return;
            Vector3 position = transform.position;
            position.y = Mathf.MoveTowards(position.y, best, speed * Time.deltaTime);
            transform.position = position;
        }

        void Strike(float step)
        {
            Vector3 half = new Vector3(HalfWidth, height * 0.5f, 0.5f + step);
            int count = Physics.OverlapBoxNonAlloc(transform.position + Vector3.up * half.y, half, overlaps, transform.rotation, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                CombatTarget target = overlaps[i].GetComponentInParent<CombatTarget>();
                if (target != null && struck.Add(target)) target.ReceiveHit(Cast.CreateHit(direction));
            }
        }
    }
}
