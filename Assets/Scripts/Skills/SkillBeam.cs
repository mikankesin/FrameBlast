using System.Collections.Generic;
using FrameBlast.Combat;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Skills
{
    /// <summary>
    /// 敵を貫くビーム。出ている間は、狙っている方へ向き続ける。
    /// ダメージは何回かに分けて当たる。壁や地面では止まる。
    /// </summary>
    public class SkillBeam : SkillEffect
    {
        [Header("ビーム")]
        [Tooltip("出ている時間（秒）")]
        [SerializeField, Min(0.1f)] float duration = 0.9f;
        [Tooltip("当たる回数。威力はこの数で分ける")]
        [SerializeField, Min(1)] int ticks = 3;
        [Tooltip("届く距離（m）")]
        [SerializeField, Min(1f)] float range = 30f;
        [Tooltip("当たり判定の太さ（半径、m）")]
        [SerializeField, Min(0.05f)] float radius = 0.6f;
        [Tooltip("ビームが出る位置を、技が出る位置からどれだけずらすか（プレイヤーから見た向き、m）。真後ろから見ても、体に隠れないようにする")]
        [SerializeField] Vector3 originOffset = new Vector3(0.65f, 0f, 0.2f);
        [Tooltip("狙いを追いかける速さ（度/秒）")]
        [SerializeField, Min(0f)] float turnSpeed = 120f;

        [Header("参照")]
        [Tooltip("ビームの線（芯と、周りの光）")]
        [SerializeField] LineRenderer[] lines;
        [Tooltip("ビームの先の光")]
        [SerializeField] Transform impact;
        [Tooltip("ビームの根元の光")]
        [SerializeField] Transform muzzleVisual;

        static readonly RaycastHit[] hits = new RaycastHit[64];

        readonly HashSet<CombatTarget> struck = new HashSet<CombatTarget>();
        PlayerMovement movement;
        float[] lineWidths;
        Vector3 direction;
        float age;
        int ticked;

        public override bool IsBusy => age < duration;
        protected override Vector3 CastPosition => FindOrigin();

        protected override void OnPlay()
        {
            movement = Cast.Caster.GetComponent<PlayerMovement>();
            lineWidths = System.Array.ConvertAll(lines, l => l.widthMultiplier * Reach);
            direction = (Cast.AimPoint - FindOrigin()).normalized;
            UpdateBeam();
        }

        // プレイヤーが動いたあとの位置から出す
        void LateUpdate()
        {
            age += Time.deltaTime;

            Vector3 wanted = (Cast.AimPoint - FindOrigin()).normalized;
            direction = Vector3.RotateTowards(direction, wanted, turnSpeed * Mathf.Deg2Rad * Time.deltaTime, 0f);
            if (movement != null) movement.Face(direction);
            float length = UpdateBeam();

            while (ticked < ticks && age >= duration * (ticked + 0.3f) / ticks)
            {
                ticked++;
                Strike(length);
            }
            if (age >= duration) Destroy(gameObject);
        }

        /// <summary>ビームが出る位置。横に壁があるときは、壁の中から出ないように、ずらさない</summary>
        Vector3 FindOrigin()
        {
            Vector3 muzzle = Cast.Muzzle.position;
            Vector3 offset = Cast.Caster.rotation * originOffset;
            float distance = offset.magnitude;
            bool blocked = distance > 0f && FreeDistance(muzzle, offset / distance, distance) < distance;
            return blocked ? muzzle : muzzle + offset;
        }

        /// <summary>from から壁や地面に当たるまでの長さ（最大 max）</summary>
        float FreeDistance(Vector3 from, Vector3 towards, float max)
        {
            float free = max;
            int count = Physics.RaycastNonAlloc(from, towards, hits, max, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
                if (hits[i].distance < free && IsObstacle(hits[i].collider)) free = hits[i].distance;
            return free;
        }

        /// <summary>見た目を合わせて、壁や地面までの長さを返す</summary>
        float UpdateBeam()
        {
            Vector3 origin = FindOrigin();
            float length = FreeDistance(origin, direction, range);

            transform.SetPositionAndRotation(origin, Quaternion.LookRotation(direction));
            Vector3 end = origin + direction * length;
            impact.position = end;

            // 出始めに細く、すぐ太くなって、終わりにまた細くなる
            float t = age / duration;
            float shape = Mathf.Clamp01(t / 0.12f) * Mathf.Clamp01((1f - t) / 0.25f);
            float flicker = 1f + 0.12f * Mathf.Sin(age * 70f);
            for (int i = 0; i < lines.Length; i++)
            {
                // 太さを途中で変えられるように、間にも点を置く
                int last = lines[i].positionCount - 1;
                for (int p = 0; p <= last; p++) lines[i].SetPosition(p, Vector3.Lerp(origin, end, (float)p / last));
                lines[i].widthMultiplier = lineWidths[i] * shape * flicker;
            }
            Vector3 scale = Vector3.one * Mathf.Max(0.01f, shape * flicker * Reach);
            impact.localScale = scale;
            if (muzzleVisual != null) muzzleVisual.localScale = scale;
            return length;
        }

        void Strike(float length)
        {
            struck.Clear();
            Vector3 origin = FindOrigin();
            int count = Physics.SphereCastNonAlloc(origin, radius * Reach, direction, hits, length, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                CombatTarget target = hits[i].collider.GetComponentInParent<CombatTarget>();
                if (target == null || !struck.Add(target)) continue;
                // 始めから重なっているときは、当たった位置が取れない
                Vector3 point = hits[i].distance > 0f ? hits[i].point : target.AimPoint;
                HitTarget(target, point, direction, 1f / ticks);
            }
        }
    }
}
