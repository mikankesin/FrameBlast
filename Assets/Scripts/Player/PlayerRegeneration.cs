using FrameBlast.Combat;
using FrameBlast.Enemies;
using FrameBlast.Equipment;
using UnityEngine;

namespace FrameBlast.Player
{
    /// <summary>戦っていない間、体力を少しずつ回復する</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Health), typeof(PlayerHitReceiver))]
    public class PlayerRegeneration : MonoBehaviour
    {
        [Tooltip("最後に攻撃を受けてから、回復し始めるまでの時間（秒）")]
        [SerializeField, Min(0f)] float delay = 6f;
        [Tooltip("1 秒に回復する体力")]
        [SerializeField, Min(0f)] float healPerSecond = 4f;

        Health health;
        PlayerHitReceiver hits;
        PlayerStats stats;
        float lastHitTime = float.NegativeInfinity;

        void Awake()
        {
            health = GetComponent<Health>();
            hits = GetComponent<PlayerHitReceiver>();
            stats = GetComponent<PlayerStats>();
        }

        void OnEnable() => hits.HitTaken += OnHitTaken;
        void OnDisable() => hits.HitTaken -= OnHitTaken;

        void OnHitTaken(Hit hit) => lastHitTime = Time.time;

        void Update()
        {
            if (health.IsFull || health.IsDead || Time.time - lastHitTime < delay || EnemyBrain.AnyFighting) return;
            float speed = stats != null ? stats.Current.Multiplier(PlayerStat.Regeneration) : 1f;
            health.Heal(healPerSecond * speed * Time.deltaTime);
        }
    }
}
