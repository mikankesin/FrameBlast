using System.Collections.Generic;
using FrameBlast.Combat;
using FrameBlast.Effects;
using UnityEngine;

namespace FrameBlast.Skills
{
    /// <summary>回りながら飛び、手元に戻ってくる星。敵を貫き、行きと帰りで 1 回ずつ当たる</summary>
    public class SkillBoomerang : SkillEffect
    {
        [Header("飛ぶ")]
        [Tooltip("届く距離（m）")]
        [SerializeField, Min(1f)] float range = 13f;
        [Tooltip("端に着くまでの時間（秒）")]
        [SerializeField, Min(0.1f)] float outTime = 0.65f;
        [Tooltip("戻る速さ（m/秒）")]
        [SerializeField, Min(1f)] float returnSpeed = 20f;
        [Tooltip("地面からの高さ（m）")]
        [SerializeField, Min(0f)] float height = 0.9f;
        [Tooltip("当たり判定の半径（m）")]
        [SerializeField, Min(0.1f)] float hitRadius = 1.4f;

        [Header("参照")]
        [Tooltip("回す見た目")]
        [SerializeField] Transform visual;
        [Tooltip("回る速さ（度/秒）")]
        [SerializeField] float spinSpeed = 1080f;

        [Tooltip("手元に戻ったときに出すもの")]
        [SerializeField] OneShotEffect catchEffect;

        /// <summary>手元に着いたとみなす距離（m）</summary>
        const float CatchDistance = 0.9f;
        /// <summary>戻れないときに消えるまでの時間（秒）</summary>
        const float MaxReturnTime = 3f;

        static readonly RaycastHit[] hits = new RaycastHit[16];

        readonly HashSet<CombatTarget> struck = new HashSet<CombatTarget>();
        Vector3 direction;
        float radius;
        float age;
        bool isReturning;

        protected override void OnPlay()
        {
            direction = Flat(Cast.AimPoint - Cast.Caster.position);
            direction = direction.sqrMagnitude > 0.01f ? direction.normalized : Cast.Caster.forward;
            radius = hitRadius * Reach;
            visual.localScale *= Reach;
        }

        void Update()
        {
            float previous = age;
            age += Time.deltaTime;
            visual.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.Self);

            if (isReturning) MoveBack();
            else MoveOut(previous);
        }

        void MoveOut(float previousAge)
        {
            // 出だしは速く、端に近づくほどゆっくり
            float step = range * (Ease(age / outTime) - Ease(previousAge / outTime));
            if (IsBlocked(step)) StartReturn();
            else
            {
                MoveTo(transform.position + direction * step);
                if (age >= outTime) StartReturn();
            }
        }

        void StartReturn()
        {
            isReturning = true;
            age = 0f;
            // 帰りにも、もう一度当たるようにする
            struck.Clear();
        }

        void MoveBack()
        {
            Vector3 home = Cast.Caster.position;
            float speed = returnSpeed * Mathf.Clamp01(0.25f + age * 3f);
            Vector3 to = Flat(home - transform.position);
            float step = speed * Time.deltaTime;
            if (to.magnitude <= CatchDistance + step || age > MaxReturnTime)
            {
                PlayEffect(catchEffect, transform.position, transform.rotation, 0.7f);
                Destroy(gameObject);
                return;
            }
            MoveTo(transform.position + to.normalized * step);
        }

        /// <summary>地面からの高さを保って進み、通り道の敵に当てる</summary>
        void MoveTo(Vector3 next)
        {
            if (TryFindGround(next, out float ground))
                next.y = Mathf.MoveTowards(next.y, ground + height, 12f * Time.deltaTime);

            // 1 フレームで大きく動いても、間の敵を飛ばさない
            Vector3 from = transform.position;
            int steps = Mathf.Max(1, Mathf.CeilToInt(Vector3.Distance(from, next) / radius));
            for (int i = 1; i <= steps; i++) HitInSphere(Vector3.Lerp(from, next, (float)i / steps), radius, struck);
            transform.position = next;
        }

        /// <summary>前に壁があるか（登れる坂は通る）</summary>
        bool IsBlocked(float step)
        {
            int count = Physics.RaycastNonAlloc(transform.position, direction, hits, step + 0.5f, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
                if (IsObstacle(hits[i].collider) && Vector3.Angle(hits[i].normal, Vector3.up) > 50f) return true;
            return false;
        }

        static float Ease(float t)
        {
            t = Mathf.Clamp01(t);
            return 1f - (1f - t) * (1f - t);
        }
    }
}
