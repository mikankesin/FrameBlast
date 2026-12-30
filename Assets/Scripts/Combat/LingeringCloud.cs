using System.Collections.Generic;
using FrameBlast.Audio;
using UnityEngine;

namespace FrameBlast.Combat
{
    /// <summary>
    /// しばらくその場に残る雲（キノコの胞子など）。中にいる相手に、一定の間隔で当たり続ける。
    /// 敵が出した雲はプレイヤーだけに、プレイヤーが出した雲は敵だけに当たる。
    /// </summary>
    public class LingeringCloud : MonoBehaviour
    {
        static readonly int ColorId = Shader.PropertyToID("_Color");
        static readonly Collider[] overlaps = new Collider[64];

        [Header("当たり判定")]
        [Tooltip("雲の広さ（半径、m）")]
        [SerializeField, Min(0.1f)] float radius = 2.6f;
        [Tooltip("残っている時間（秒）")]
        [SerializeField, Min(0.1f)] float duration = 4f;
        [Tooltip("広がりきるまでの時間（秒）。この間は当たり判定も小さい")]
        [SerializeField, Min(0.01f)] float growTime = 0.5f;
        [Tooltip("中にいる相手に当たる間隔（秒）")]
        [SerializeField, Min(0.05f)] float tickInterval = 0.8f;
        [Tooltip("1 回に当たるダメージ（受け取った威力にかける割合）")]
        [SerializeField, Range(0f, 1f)] float damageScale = 0.3f;

        [Header("見た目")]
        [Tooltip("胞子の粒。消えるときは、新しい粒を止めて自然に消す")]
        [SerializeField] ParticleSystem[] particles = new ParticleSystem[0];
        [Tooltip("属性の色に染めるもの")]
        [SerializeField] Renderer[] tintRenderers = new Renderer[0];
        [Tooltip("色の明るさ")]
        [SerializeField, Min(0f)] float brightness = 1f;

        [Header("エフェクト")]
        [Tooltip("中の相手に当たったときのエフェクトの組。空なら出さない")]
        [SerializeField] ImpactEffectSet impactEffects;
        [Tooltip("当たったときのエフェクトの大きさの倍率")]
        [SerializeField, Min(0f)] float impactScale = 0.5f;

        [Header("音")]
        [Tooltip("雲が出た音")]
        [SerializeField] SoundData releaseSound;

        readonly HashSet<IHittable> struck = new HashSet<IHittable>();
        Hit hit;
        bool fromEnemy;
        float size = 1f;
        bool released;
        float age;
        float nextTickTime;

        /// <summary>広がりきったときの広さ（半径、m）</summary>
        public float Radius => radius * size;
        /// <summary>残っている時間（秒）</summary>
        public float Duration => duration;

        /// <summary>今の広がり（m）</summary>
        float CurrentRadius => radius * size * Mathf.Clamp01(age / growTime);

        /// <summary>雲を出す。byEnemy は、敵が出したか。scale は広さの倍率</summary>
        public void Release(Hit payload, bool byEnemy, float scale = 1f)
        {
            // 押し出さないように、向きのない攻撃にする
            hit = new Hit(payload.Damage * damageScale, payload.Element, payload.Potency, Vector3.zero, payload.Source, reactionScale: payload.ReactionScale);
            fromEnemy = byEnemy;
            size = scale;
            transform.localScale *= scale;
            released = true;
            // 出た瞬間には当てず、広がりはじめに逃げる間を残す
            nextTickTime = growTime * 0.6f;
            Tint(ElementColors.For(payload.Element) * brightness);
            foreach (ParticleSystem p in particles) p.Play();
            SoundPlayer.PlayAt(releaseSound, transform.position);
        }

        void Update()
        {
            if (!released) return;

            age += Time.deltaTime;
            if (age >= duration)
            {
                Fade();
                return;
            }
            if (age < nextTickTime) return;
            nextTickTime += tickInterval;
            Strike();
        }

        void Strike()
        {
            struck.Clear();
            int count = Physics.OverlapSphereNonAlloc(transform.position, CurrentRadius, overlaps, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                IHittable target = overlaps[i].GetComponentInParent<IHittable>();
                if (target == null || target is CombatTarget == fromEnemy) continue;
                if (!struck.Add(target)) continue;
                target.ReceiveHit(hit);
                if (impactEffects != null) impactEffects.PlayHit(hit.Element, overlaps[i].bounds.center, Vector3.zero, impactScale);
            }
        }

        void Fade()
        {
            released = false;
            // 残った粒が消えるまで待ってから片付ける
            float remaining = 0f;
            foreach (ParticleSystem p in particles)
            {
                p.Stop(true, ParticleSystemStopBehavior.StopEmitting);
                remaining = Mathf.Max(remaining, p.main.startLifetime.constantMax);
            }
            Destroy(gameObject, remaining);
        }

        void Tint(Color color)
        {
            MaterialPropertyBlock block = new MaterialPropertyBlock();
            foreach (Renderer r in tintRenderers)
            {
                r.GetPropertyBlock(block);
                block.SetColor(ColorId, color);
                r.SetPropertyBlock(block);
            }
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.6f, 0.2f, 0.8f);
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }
}
