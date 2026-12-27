using System;
using System.Collections.Generic;
using FrameBlast.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FrameBlast.Items
{
    /// <summary>
    /// アイテムを拾う。近くに落ちているものを調べ、Interact を押すと、いちばん近いものを 1 つ拾う。
    /// </summary>
    [RequireComponent(typeof(PlayerItems), typeof(PlayerAim))]
    public class ItemCollector : MonoBehaviour
    {
        [Tooltip("InputSystem_Actions の Player/Interact")]
        [SerializeField] InputActionReference interactAction;
        [Tooltip("この距離まで近づくと拾える（m）")]
        [SerializeField, Min(0.1f)] float reach = 2.2f;

        readonly List<ItemPickup> nearby = new List<ItemPickup>();
        PlayerItems items;
        PlayerAim aim;
        int pickedFrame = -1;

        /// <summary>アイテムを手に入れたとき（アイテム、数）</summary>
        public event Action<ItemData, int> Collected;

        /// <summary>今、近づいて拾えるもの。近い順。構えている間は空</summary>
        public IReadOnlyList<ItemPickup> Nearby => nearby;

        /// <summary>このフレームに、ボタンで拾ったか（同じボタンで、別のことをしないため）</summary>
        public bool PickedThisFrame => pickedFrame == Time.frameCount;

        /// <summary>画面に出す、拾うボタンの名前</summary>
        public string ButtonName => interactAction.action.GetBindingDisplayString(0);

        void Awake()
        {
            items = GetComponent<PlayerItems>();
            aim = GetComponent<PlayerAim>();
        }

        void OnEnable()
        {
            interactAction.action.Enable();
        }

        void Update()
        {
            FindNearby();
            if (nearby.Count == 0 || !interactAction.action.WasPressedThisFrame()) return;
            pickedFrame = Time.frameCount;
            Collect(nearby[0]);
            nearby.RemoveAt(0);
        }

        void FindNearby()
        {
            nearby.Clear();
            if (aim.IsAiming) return;

            Vector3 position = transform.position;
            foreach (ItemPickup pickup in ItemPickup.Active)
            {
                if ((pickup.transform.position - position).sqrMagnitude <= reach * reach) nearby.Add(pickup);
            }
            if (nearby.Count > 1)
                nearby.Sort((a, b) => (a.transform.position - position).sqrMagnitude.CompareTo((b.transform.position - position).sqrMagnitude));
        }

        /// <summary>落ちているものを拾って、持ち物に入れる</summary>
        public void Collect(ItemPickup pickup)
        {
            ItemData item = pickup.Item;
            int count = pickup.Count;
            pickup.Collect(transform);
            Receive(item, count);
        }

        /// <summary>落ちているもの以外から手に入れて、持ち物に入れる（SupplyBox など）</summary>
        public void Receive(ItemData item, int count)
        {
            items.Add(item, count);
            Collected?.Invoke(item, count);
        }
    }
}
