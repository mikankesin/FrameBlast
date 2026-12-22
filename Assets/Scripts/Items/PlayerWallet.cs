using System;
using UnityEngine;

namespace FrameBlast.Items
{
    /// <summary>プレイヤーが持っているお金（コイン）</summary>
    [DisallowMultipleComponent]
    public class PlayerWallet : MonoBehaviour
    {
        [Tooltip("最初から持っているコイン")]
        [SerializeField, Min(0)] int startingMoney;

        public int Money { get; private set; }

        /// <summary>コインが増えた・減ったとき。変わった分（減ったときはマイナス）を渡す</summary>
        public event Action<int> Changed;

        void Awake()
        {
            Money = startingMoney;
        }

        public void Add(int amount)
        {
            if (amount <= 0) return;
            Money += amount;
            Changed?.Invoke(amount);
        }

        /// <summary>セーブしてあった金額に戻す。手に入れたわけではないので、増えた分は 0 で知らせる</summary>
        public void Restore(int money)
        {
            Money = Mathf.Max(0, money);
            Changed?.Invoke(0);
        }

        public bool CanPay(int amount) => Money >= amount;

        /// <summary>コインを払う。足りなければ、払わずに false</summary>
        public bool TryPay(int amount)
        {
            if (amount < 0 || !CanPay(amount)) return false;
            if (amount == 0) return true;
            Money -= amount;
            Changed?.Invoke(-amount);
            return true;
        }
    }
}
