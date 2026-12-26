using System;
using FrameBlast.Items;
using FrameBlast.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FrameBlast.Facilities
{
    /// <summary>
    /// 近くの施設を調べ、Interact を押すと使う。
    /// 同じボタンでアイテムも拾うので、拾えるものが近くにあるときは、そちらを先にする。
    /// </summary>
    [RequireComponent(typeof(ItemCollector), typeof(PlayerAim))]
    public class FacilityUser : MonoBehaviour
    {
        [Tooltip("InputSystem_Actions の Player/Interact")]
        [SerializeField] InputActionReference interactAction;

        ItemCollector collector;
        PlayerAim aim;

        /// <summary>施設を使ったとき</summary>
        public event Action<Facility> Used;

        /// <summary>今使える、いちばん近い施設。なければ null</summary>
        public Facility Current { get; private set; }

        /// <summary>画面に出す、使うボタンの名前</summary>
        public string ButtonName => interactAction.action.GetBindingDisplayString(0);

        void Awake()
        {
            collector = GetComponent<ItemCollector>();
            aim = GetComponent<PlayerAim>();
        }

        // ItemCollector が拾い終わったあとに見るため、LateUpdate で調べる
        void LateUpdate()
        {
            bool busy = aim.IsAiming || collector.PickedThisFrame || collector.Nearby.Count > 0;
            Current = busy ? null : FindNearest();
            if (Current == null || !interactAction.action.WasPressedThisFrame()) return;
            Current.Use();
            Used?.Invoke(Current);
        }

        Facility FindNearest()
        {
            Facility nearest = null;
            float best = float.PositiveInfinity;
            foreach (Facility facility in Facility.Active)
            {
                float distance = (facility.UsePosition - transform.position).sqrMagnitude;
                if (distance > facility.Reach * facility.Reach || distance >= best) continue;
                best = distance;
                nearest = facility;
            }
            return nearest;
        }
    }
}
