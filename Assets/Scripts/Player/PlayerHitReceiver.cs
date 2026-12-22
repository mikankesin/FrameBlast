using System;
using FrameBlast.Combat;
using FrameBlast.Equipment;
using UnityEngine;

namespace FrameBlast.Player
{
    /// <summary>
    /// プレイヤーが敵の攻撃を受けるところ。
    /// 当たると体力（Health）が減る。0 になったあとの流れは PlayerDefeat が受け持つ。
    /// 回避中・突進中と、当たった直後の少しの間は当たらない。
    /// この部品を止めている間は、敵はプレイヤーを見失い、攻撃も当たらない。
    /// </summary>
    [RequireComponent(typeof(PlayerMovement), typeof(Health))]
    public class PlayerHitReceiver : MonoBehaviour, IHittable
    {
        [Tooltip("当たってから、次に当たるようになるまでの時間（秒）")]
        [SerializeField, Min(0f)] float invincibleTime = 0.8f;
        [Tooltip("敵が狙う高さ（足元から、m）")]
        [SerializeField, Min(0f)] float aimHeight = 1f;

        [Header("開発用")]
        [SerializeField] bool logHits = true;

        PlayerMovement movement;
        Health health;
        PlayerStats stats;
        float lastHitTime = float.NegativeInfinity;

        /// <summary>今シーンにいるプレイヤー（敵が狙う相手）。いなければ null</summary>
        public static PlayerHitReceiver Current { get; private set; }

        /// <summary>攻撃が当たったとき（体力が減ったあと）</summary>
        public event Action<Hit> HitTaken;

        /// <summary>敵が狙う位置（ワールド座標）</summary>
        public Vector3 AimPoint => transform.position + Vector3.up * aimHeight;

        void Awake()
        {
            movement = GetComponent<PlayerMovement>();
            health = GetComponent<Health>();
            stats = GetComponent<PlayerStats>();
        }

        void OnEnable()
        {
            Current = this;
        }

        void OnDisable()
        {
            if (Current == this) Current = null;
        }

        /// <summary>今から少しの間、攻撃が当たらないようにする（村に戻った直後など）</summary>
        public void StartInvincible() => lastHitTime = Time.time;

        public void ReceiveHit(Hit hit)
        {
            if (!isActiveAndEnabled || health.IsDead) return;
            if (movement.IsDodging || movement.IsCharging)
            {
                if (logHits) Debug.Log("[Player] 攻撃を回避した");
                return;
            }
            float invincible = invincibleTime * (stats != null ? stats.Current.Multiplier(PlayerStat.InvincibleTime) : 1f);
            if (Time.time - lastHitTime < invincible) return;

            StartInvincible();
            health.TakeDamage(hit.Damage);
            HitTaken?.Invoke(hit);
            if (logHits) Debug.Log($"[Player] {(hit.Source != null ? hit.Source.name : "攻撃")} の攻撃が当たった（{hit.Damage:0.#}・属性 {hit.Element}）。残りの体力 {health.Current:0.#}");
        }
    }
}
