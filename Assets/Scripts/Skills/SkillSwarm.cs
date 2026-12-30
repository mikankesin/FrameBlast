using System.Collections.Generic;
using FrameBlast.Combat;
using UnityEngine;

namespace FrameBlast.Skills
{
    /// <summary>虫を次々に放つ。虫は散らばって飛び出し、近くの敵に分かれて向かっていく</summary>
    public class SkillSwarm : SkillEffect
    {
        [Header("虫")]
        [SerializeField] Projectile bug;
        [Tooltip("出す虫の数")]
        [SerializeField, Min(1)] int count = 8;
        [Tooltip("1 匹ずつ放つ間隔（秒）")]
        [SerializeField, Min(0f)] float interval = 0.07f;
        [Tooltip("虫 1 匹の威力の割合")]
        [SerializeField, Range(0f, 1f)] float damageShare = 0.22f;
        [Tooltip("飛び出すときに散らばる角度（度、左右それぞれ）")]
        [SerializeField, Range(0f, 90f)] float spreadAngle = 50f;
        [Tooltip("飛び出すときに上を向く角度（度）")]
        [SerializeField, Range(0f, 80f)] float liftAngle = 30f;

        [Header("狙う相手")]
        [Tooltip("狙える距離（m）")]
        [SerializeField, Min(1f)] float searchRange = 18f;
        [Tooltip("分かれて狙う相手の数")]
        [SerializeField, Min(1)] int maxTargets = 4;

        readonly List<CombatTarget> targets = new List<CombatTarget>();
        int released;
        float age;

        protected override void OnPlay()
        {
            Vector3 aimPoint = Cast.AimPoint;
            foreach (CombatTarget target in CombatTarget.Active)
                if (Vector3.Distance(target.transform.position, Cast.Caster.position) <= searchRange) targets.Add(target);
            // 狙った場所に近い相手から選ぶ
            targets.Sort((a, b) => (a.AimPoint - aimPoint).sqrMagnitude.CompareTo((b.AimPoint - aimPoint).sqrMagnitude));
            if (targets.Count > maxTargets) targets.RemoveRange(maxTargets, targets.Count - maxTargets);
        }

        int Total => Mathf.RoundToInt(count * Reach);

        void Update()
        {
            while (released < Total && age >= released * interval) Release();
            age += Time.deltaTime;
            if (released >= Total) Destroy(gameObject);
        }

        void Release()
        {
            CombatTarget target = targets.Count > 0 ? targets[released % targets.Count] : null;
            // 左右に交互に散らす
            float side = (released % 2 == 0 ? 1f : -1f) * Random.Range(0.3f, 1f) * spreadAngle;
            Vector3 forward = Flat(Cast.AimPoint - Cast.Caster.position);
            if (forward.sqrMagnitude < 0.01f) forward = Cast.Caster.forward;
            Vector3 direction = Quaternion.LookRotation(forward) * Quaternion.Euler(-liftAngle, side, 0f) * Vector3.forward;

            Projectile shot = Instantiate(bug, Cast.Muzzle.position, Quaternion.LookRotation(direction));
            shot.Launch(Cast.CreateHit(direction, damageShare), direction, target, Cast.Caster);
            released++;
        }
    }
}
