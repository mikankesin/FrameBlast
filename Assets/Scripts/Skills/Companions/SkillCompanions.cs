using System.Collections.Generic;
using FrameBlast.Combat;
using FrameBlast.Effects;
using FrameBlast.Enemies;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Skills
{
    /// <summary>
    /// 仲間を呼ぶ。仲間は決まった時間だけついてきて、近くの敵と戦い、帰っていく。
    /// どの敵と戦うかは、ここで決めて仲間に教える。動き方は Companion を継承した仲間ごとに違う。
    /// </summary>
    public class SkillCompanions : SkillEffect
    {
        [Header("仲間")]
        [SerializeField] Companion companionPrefab;
        [Tooltip("出す仲間の数")]
        [SerializeField, Min(1)] int count = 3;
        [Tooltip("一緒にいる時間（秒）")]
        [SerializeField, Min(1f)] float duration = 15f;
        [Tooltip("1 回の攻撃の威力の割合")]
        [SerializeField, Min(0f)] float damageShare = 0.2f;

        [Header("狙う相手（プレイヤーからの距離、m）")]
        [Tooltip("戦っている敵を狙う距離")]
        [SerializeField, Min(1f)] float fightRange = 18f;
        [Tooltip("まだ戦っていない敵を狙う距離")]
        [SerializeField, Min(1f)] float searchRange = 11f;
        [Tooltip("ほかの仲間が狙っている敵を、これだけ遠くにいるとみなす（分かれて戦うように）")]
        [SerializeField, Min(0f)] float sharePenalty = 3f;

        [Header("出てくるとき")]
        [Tooltip("プレイヤーの足元に出すもの。空なら出さない")]
        [SerializeField] OneShotEffect summonEffect;

        readonly List<Companion> companions = new List<Companion>();
        readonly HashSet<CombatTarget> struck = new HashSet<CombatTarget>();
        IShotReceiver captureCamera;
        float age;
        bool isDismissed;

        public override float ActiveTime => duration;

        protected override void OnPlay()
        {
            captureCamera = Cast.Caster.GetComponent<IShotReceiver>();
            PlayGroundEffect(summonEffect, Cast.Caster.position);
            for (int i = 0; i < count; i++)
            {
                Companion companion = Instantiate(companionPrefab, transform.position, Cast.Caster.rotation, transform);
                companions.Add(companion);
                companion.Join(this, Cast, i, count);
            }
        }

        void Update()
        {
            age += Time.deltaTime;
            if (age >= duration) Dismiss();
            companions.RemoveAll(c => c == null);
            if (companions.Count == 0) Destroy(gameObject);
        }

        /// <summary>仲間を帰らせる</summary>
        public override void Dismiss()
        {
            if (isDismissed) return;
            isDismissed = true;
            foreach (Companion companion in companions)
                if (companion != null) companion.Leave();
        }

        /// <summary>
        /// companion が次に戦う敵。戦っている敵を先に選び、いなければ近くの敵を選ぶ。いなければ null。
        /// 使い捨てカメラを構えている間は、捕まえる相手を倒さないように待つ。
        /// </summary>
        public CombatTarget FindTarget(Companion companion)
        {
            if (captureCamera != null && captureCamera.IsActive) return null;

            CombatTarget best = null;
            bool bestIsFighting = false;
            float bestScore = float.PositiveInfinity;
            foreach (CombatTarget target in CombatTarget.Active)
            {
                if (!CanFight(target, out bool isFighting) || bestIsFighting && !isFighting) continue;
                float score = Vector3.Distance(companion.transform.position, target.transform.position);
                foreach (Companion other in companions)
                    if (other != null && other != companion && other.Target == target) score += sharePenalty;
                if (isFighting == bestIsFighting && score >= bestScore) continue;
                best = target;
                bestIsFighting = isFighting;
                bestScore = score;
            }
            return best;
        }

        bool CanFight(CombatTarget target, out bool isFighting)
        {
            isFighting = false;
            if (target.Health.IsDead || target.IsConcealed) return false;
            if (target.TryGetComponent(out EnemyBrain enemy))
            {
                // 宝箱のふりをしているミミックの正体を、仲間がばらさないようにする
                if (enemy.State == EnemyState.Disguise) return false;
                isFighting = enemy.IsFighting;
            }
            return Vector3.Distance(Cast.Caster.position, target.transform.position) <= (isFighting ? fightRange : searchRange);
        }

        /// <summary>target 1 体に、仲間の攻撃を当てる</summary>
        public void Strike(CombatTarget target, Vector3 point, Vector3 direction) => HitTarget(target, point, direction, damageShare);

        /// <summary>丸い範囲の敵に、仲間の攻撃を当てる</summary>
        public void StrikeAround(Vector3 center, float radius)
        {
            struck.Clear();
            HitInSphere(center, radius, struck, damageShare);
        }
    }
}
