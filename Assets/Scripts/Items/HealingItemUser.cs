using System;
using FrameBlast.Combat;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FrameBlast.Items
{
    /// <summary>回復アイテムを使う。ボタンを押すと quickItem を使い、持ち物画面からは選んだものを使う</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PlayerInventory), typeof(Health))]
    public class HealingItemUser : MonoBehaviour
    {
        [Tooltip("InputSystem_Actions の Player/Heal")]
        [SerializeField] InputActionReference healAction;
        [Tooltip("ボタンですぐに使う回復アイテム")]
        [SerializeField] HealingItemData quickItem;
        [Tooltip("続けて使えるようになるまでの時間（秒）。連打で使いすぎるのを防ぐ")]
        [SerializeField, Min(0f)] float interval = 0.6f;

        PlayerInventory inventory;
        Health health;
        float lastUseTime = float.NegativeInfinity;

        /// <summary>使おうとしたとき（使えなかったときも知らせる）</summary>
        public event Action<HealingResult> Tried;

        public HealingItemData QuickItem => quickItem;

        /// <summary>画面に出す、使うボタンの名前</summary>
        public string ButtonName => healAction.action.GetBindingDisplayString(0);

        void Awake()
        {
            inventory = GetComponent<PlayerInventory>();
            health = GetComponent<Health>();
        }

        void OnEnable()
        {
            healAction.action.Enable();
        }

        void Update()
        {
            if (healAction.action.WasPressedThisFrame()) Use(quickItem);
        }

        /// <summary>item を 1 つ使って、体力を回復する。使えなければ減らない</summary>
        public HealingResult Use(HealingItemData item)
        {
            HealingResult result = TryUse(item);
            Tried?.Invoke(result);
            return result;
        }

        HealingResult TryUse(HealingItemData item)
        {
            // メニューを開いている間は時間が止まっているので、止まらない時計で数える
            if (health.IsDead || Time.unscaledTime - lastUseTime < interval) return HealingResult.NotNow;
            if (inventory.CountOf(item) == 0) return HealingResult.NoItem;
            if (health.IsFull) return HealingResult.FullHealth;

            lastUseTime = Time.unscaledTime;
            // 先に回復する。数が変わった知らせで画面が作り直されるとき、新しい体力が出るように
            health.Heal(item.HealAmount);
            inventory.TryTake(item, 1);
            return HealingResult.Ok;
        }
    }
}
