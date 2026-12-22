using System;
using FrameBlast.Combat;
using FrameBlast.Equipment;
using UnityEngine;

namespace FrameBlast.Player
{
    /// <summary>
    /// プレイヤーが敵の攻撃を受けるところ。
    /// 体力はまだないので、当たったことを HitTaken で知らせるだけ（画面の表示などに使う）。
    /// 回避中・突進中と、当たった直後の少しの間は当たらない。
    /// </summary>
    [RequireComponent(typeof(PlayerMovement))]
    public class PlayerHitReceiver : MonoBehaviour, IHittable
    {
        [Tooltip("当たってから、次に当たるようになるまでの時間（秒）")]
        [SerializeField, Min(0f)] float invincibleTime = 0.8f;
        [Tooltip("敵が狙う高さ（足元から、m）")]
        [SerializeField, Min(0f)] float aimHeight = 1f;

        [Header("開発用")]
        [SerializeField] bool logHits = true;

        PlayerMovement movement;
        PlayerStats stats;
        float lastHitTime = float.NegativeInfinity;

        /// <summary>今シーンにいるプレイヤー（敵が狙う相手）。いなければ null</summary>
        public static PlayerHitReceiver Current { get; private set; }

        /// <summary>攻撃が当たったとき</summary>
        public event Action<Hit> HitTaken;

        /// <summary>敵が狙う位置（ワールド座標）</summary>
        public Vector3 AimPoint => transform.position + Vector3.up * aimHeight;

        void Awake()
        {
            movement = GetComponent<PlayerMovement>();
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

        public void ReceiveHit(Hit hit)
        {
            if (movement.IsDodging || movement.IsCharging)
            {
                if (logHits) Debug.Log("[Player] 攻撃を回避した");
                return;
            }
            float invincible = invincibleTime * (stats != null ? stats.Current.Multiplier(PlayerStat.InvincibleTime) : 1f);
            if (Time.time - lastHitTime < invincible) return;

            lastHitTime = Time.time;
            HitTaken?.Invoke(hit);
            if (logHits) Debug.Log($"[Player] {(hit.Source != null ? hit.Source.name : "攻撃")} の攻撃が当たった（{hit.Damage:0.#}・属性 {hit.Element}）");
        }
    }
}
