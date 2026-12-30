using FrameBlast.Combat;
using UnityEngine;

namespace FrameBlast.Skills
{
    /// <summary>前に向けて、針を扇の形にまとめて撃つ。近いほど 1 体にたくさん当たる</summary>
    public class SkillNeedleFan : SkillEffect
    {
        [Header("針")]
        [SerializeField] Projectile needle;
        [Tooltip("出す針の数")]
        [SerializeField, Min(1)] int count = 9;
        [Tooltip("扇の広がり（度、端から端まで）")]
        [SerializeField, Range(0f, 180f)] float fanAngle = 50f;
        [Tooltip("下に向けて撃てる角度（度）")]
        [SerializeField, Range(0f, 45f)] float maxDownAngle = 5f;
        [Tooltip("針 1 本の威力の割合")]
        [SerializeField, Range(0f, 1f)] float damageShare = 0.35f;

        protected override void OnPlay()
        {
            Vector3 forward = Cast.AimPoint - transform.position;
            if (Flat(forward).sqrMagnitude < 1f) forward = Cast.Caster.forward;
            // 手前の地面を狙っているときも、奥の敵まで届くように、下向きを浅くする
            float down = Flat(forward).magnitude * Mathf.Tan(maxDownAngle * Mathf.Deg2Rad);
            forward.y = Mathf.Max(forward.y, -down);

            int total = Mathf.RoundToInt(count * Reach);
            for (int i = 0; i < total; i++)
            {
                float angle = total > 1 ? Mathf.Lerp(-0.5f, 0.5f, (float)i / (total - 1)) * fanAngle * Reach : 0f;
                Vector3 direction = (Quaternion.AngleAxis(angle, Vector3.up) * forward).normalized;
                Projectile shot = Instantiate(needle, transform.position, Quaternion.LookRotation(direction));
                shot.Launch(Cast.CreateHit(direction, damageShare), direction, null, Cast.Caster);
            }
            Destroy(gameObject);
        }
    }
}
