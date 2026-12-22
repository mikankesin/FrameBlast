using System;
using UnityEngine;

namespace FrameBlast.Combat
{
    /// <summary>体力。0 になったら倒れる</summary>
    public class Health : MonoBehaviour
    {
        [Tooltip("最大の体力")]
        [SerializeField, Min(1f)] float maxHealth = 100f;

        float current;

        /// <summary>ダメージを受けたとき（受けた量）</summary>
        public event Action<float> Damaged;
        /// <summary>体力が 0 になったとき</summary>
        public event Action Died;

        public float Max => maxHealth;
        public float Current => current;
        public float Ratio => current / maxHealth;
        public bool IsDead => current <= 0f;
        public bool IsFull => current >= maxHealth;

        void Awake()
        {
            current = maxHealth;
        }

        public void TakeDamage(float amount)
        {
            if (IsDead || amount <= 0f) return;
            current = Mathf.Max(0f, current - amount);
            Damaged?.Invoke(amount);
            if (IsDead) Died?.Invoke();
        }

        /// <summary>体力を amount だけ回復する。倒れているときは回復しない</summary>
        public void Heal(float amount)
        {
            if (IsDead || amount <= 0f) return;
            current = Mathf.Min(maxHealth, current + amount);
        }

        /// <summary>セーブしてあった体力に戻す</summary>
        public void RestoreTo(float value)
        {
            current = Mathf.Clamp(value, 0f, maxHealth);
        }

        /// <summary>体力を最大まで戻す</summary>
        public void Restore()
        {
            current = maxHealth;
        }
    }
}
