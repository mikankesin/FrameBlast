using System.Collections;
using System.Collections.Generic;
using FrameBlast.Audio;
using FrameBlast.Effects;
using UnityEngine;

namespace FrameBlast.Combat
{
    /// <summary>
    /// 反応 1 回分の流れ。色が混ざる → 新しい色が弾けて、爆発・連鎖・吸い込みが起きる → まわりに色が付く。終わると自分で消える。
    /// 相手が途中で倒れても、その場所で最後まで続く。
    /// </summary>
    public class ReactionSequence : MonoBehaviour
    {
        /// <summary>足元の地面を探す高さと距離（m）</summary>
        const float GroundSearchUp = 1f;
        const float GroundSearchDown = 6f;
        /// <summary>地面のエフェクトを浮かせる高さ（m）</summary>
        const float GroundOffset = 0.05f;

        static readonly RaycastHit[] groundHits = new RaycastHit[8];

        readonly List<CombatTarget> found = new List<CombatTarget>();
        ElementReaction reaction;
        ElementRules rules;
        CombatTarget origin;
        Hit trigger;
        Vector3 center;
        /// <summary>体の厚み（m）。エフェクトが体に埋もれないように、この分だけカメラ側に出す</summary>
        float thickness;

        /// <summary>origin が trigger を受けて起きた反応を始める</summary>
        public static void Play(ElementReaction reaction, ElementRules rules, CombatTarget origin, Hit trigger)
        {
            ReactionSequence sequence = new GameObject(nameof(ReactionSequence)).AddComponent<ReactionSequence>();
            sequence.reaction = reaction;
            sequence.rules = rules;
            sequence.origin = origin;
            sequence.trigger = trigger;
            sequence.center = origin.AimPoint;
            Vector3 extents = origin.GetBounds().extents;
            sequence.thickness = (extents.x + extents.z) * 0.5f;
            sequence.StartCoroutine(sequence.Run());
        }

        IEnumerator Run()
        {
            PlayMix();
            yield return new WaitForSeconds(rules.MixTime);

            UpdateCenter();
            EffectPlayer.PlayAt(rules.BornEffect, FrontPoint, Quaternion.identity, 1f, reaction.Color);
            foreach (SoundData sound in reaction.Sounds) SoundPlayer.PlayAt(sound, center);
            foreach (ReactionEffect effect in reaction.Effects) StartCoroutine(PlayEffect(effect));

            if (reaction.PullsFirst && reaction.PullRadius > 0f)
            {
                Pull();
                yield return new WaitForSeconds(reaction.PullDelay);
                UpdateCenter();
            }
            if (reaction.BurstRadius > 0f) Burst();
            if (reaction.ChainCount > 0) yield return Chain();
            if (!reaction.PullsFirst && reaction.PullRadius > 0f)
            {
                yield return new WaitForSeconds(reaction.PullDelay);
                UpdateCenter();
                Pull();
            }
            if (reaction.SpreadElement != Element.None) Spread();

            // 遅れて出すエフェクトが終わるのを待つ
            float longest = 0f;
            foreach (ReactionEffect effect in reaction.Effects) longest = Mathf.Max(longest, effect.delay);
            yield return new WaitForSeconds(longest);
            Destroy(gameObject);
        }

        /// <summary>2 色の光を、カメラから見て左右から混ぜる。3 色の技なら、3 方向から混ぜる</summary>
        void PlayMix()
        {
            Camera cam = Camera.main;
            Quaternion facing = cam != null ? cam.transform.rotation : Quaternion.identity;
            Vector3 point = FrontPoint;
            EffectPlayer.PlayAt(rules.MixEffect, point, facing, 1f, ElementColors.For(reaction.First));
            bool isBlend = reaction.Third != Element.None;
            float angle = isBlend ? 120f : 180f;
            EffectPlayer.PlayAt(rules.MixEffect, point, facing * Quaternion.Euler(0f, 0f, angle), 1f, ElementColors.For(reaction.Second));
            if (isBlend) EffectPlayer.PlayAt(rules.MixEffect, point, facing * Quaternion.Euler(0f, 0f, angle * 2f), 1f, ElementColors.For(reaction.Third));
        }

        /// <summary>体の表面の、カメラに向いているところ</summary>
        Vector3 FrontPoint
        {
            get
            {
                Camera cam = Camera.main;
                if (cam == null) return center;
                Vector3 toCamera = cam.transform.position - center;
                // カメラが近いときに、画面のすぐ前に出さない
                return center + toCamera.normalized * Mathf.Min(thickness, toCamera.magnitude * 0.3f);
            }
        }

        void UpdateCenter()
        {
            if (origin != null && origin.isActiveAndEnabled) center = origin.AimPoint;
        }

        IEnumerator PlayEffect(ReactionEffect entry)
        {
            if (entry.delay > 0f) yield return new WaitForSeconds(entry.delay);
            if (!entry.onGround) EffectPlayer.PlayAt(entry.effect, FrontPoint, entry.facesUp ? Quaternion.LookRotation(Vector3.up) : Quaternion.identity, entry.scale, reaction.Color);
            else if (TryFindGround(out Vector3 point, out Vector3 normal))
                EffectPlayer.PlayAt(entry.effect, point + normal * GroundOffset, Quaternion.FromToRotation(Vector3.up, normal), entry.scale, reaction.Color);
        }

        bool TryFindGround(out Vector3 point, out Vector3 normal)
        {
            point = center;
            normal = Vector3.up;
            float best = float.MaxValue;
            int count = Physics.RaycastNonAlloc(center + Vector3.up * GroundSearchUp, Vector3.down, groundHits, GroundSearchUp + GroundSearchDown, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                if (groundHits[i].distance >= best || groundHits[i].collider.GetComponentInParent<IHittable>() != null) continue;
                best = groundHits[i].distance;
                point = groundHits[i].point;
                normal = groundHits[i].normal;
            }
            return best < float.MaxValue;
        }

        // ---- 爆発・吸い込み・連鎖 ----

        void Burst()
        {
            FindTargets(center, reaction.BurstRadius);
            foreach (CombatTarget target in found)
            {
                Vector3 away = Flat(target.AimPoint - center);
                // 真ん中の相手は、攻撃が飛んできた向きに飛ばす
                if (target == origin || away.sqrMagnitude < 0.01f) away = Flat(trigger.Direction);
                away = away.normalized;
                Strike(target, away);
                if (reaction.Knockback > 0f) target.Shove(away * reaction.Knockback);
            }
        }

        void Pull()
        {
            FindTargets(center, reaction.PullRadius);
            foreach (CombatTarget target in found)
            {
                Vector3 inward = Flat(center - target.AimPoint);
                float distance = inward.magnitude - reaction.PullKeepDistance;
                if (distance > 0f) target.Shove(inward.normalized * distance);
            }
        }

        /// <summary>まわりの敵に色を付ける</summary>
        void Spread()
        {
            FindTargets(center, reaction.SpreadRadius);
            foreach (CombatTarget target in found)
            {
                if (target == origin || target.Status == null) continue;
                target.Status.Stain(reaction.SpreadElement, trigger.Potency);
            }
            if (reaction.SpreadsToOrigin && origin != null && origin.Status != null) origin.Status.Stain(reaction.SpreadElement, trigger.Potency);
        }

        IEnumerator Chain()
        {
            HashSet<CombatTarget> struck = new HashSet<CombatTarget> { origin };
            Vector3 from = center;
            for (int i = 0; i < reaction.ChainCount; i++)
            {
                CombatTarget next = FindNearest(from, reaction.ChainRange, struck);
                if (next == null) yield break;
                struck.Add(next);
                Vector3 to = next.AimPoint;
                if (reaction.ChainArc != null) Instantiate(reaction.ChainArc).Play(from, to, reaction.Color);
                Strike(next, Flat(to - from).normalized);
                if (next.Status != null && !next.Health.IsDead) next.Status.Grant(ElementCondition.Shocked, reaction.ChainStun * rules.DurationScale(trigger.Potency));
                from = to;
                yield return new WaitForSeconds(reaction.ChainStep);
            }
        }

        void Strike(CombatTarget target, Vector3 direction)
        {
            float damage = reaction.AreaDamage(trigger, rules.DurationScale(trigger.Potency)) * trigger.ReactionScale;
            target.ReceiveReactionHit(new Hit(damage, reaction.AreaElement, trigger.Potency, direction, trigger.Source), reaction);
        }

        /// <summary>radius の中の敵を found に入れる。当てている間に倒れて一覧から抜けるので、先に写しておく</summary>
        void FindTargets(Vector3 point, float radius)
        {
            found.Clear();
            foreach (CombatTarget target in CombatTarget.Active)
            {
                if (Distance(target, point) <= radius) found.Add(target);
            }
        }

        static CombatTarget FindNearest(Vector3 point, float range, HashSet<CombatTarget> except)
        {
            CombatTarget nearest = null;
            float best = range;
            foreach (CombatTarget target in CombatTarget.Active)
            {
                if (except.Contains(target)) continue;
                float distance = Distance(target, point);
                if (distance > best) continue;
                best = distance;
                nearest = target;
            }
            return nearest;
        }

        /// <summary>point から、相手の体の中心までの距離</summary>
        static float Distance(CombatTarget target, Vector3 point) => Vector3.Distance(target.AimPoint, point);

        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
    }
}
