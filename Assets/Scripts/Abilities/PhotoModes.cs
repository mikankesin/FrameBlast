using System;
using System.Collections.Generic;
using FrameBlast.Photography;
using FrameBlast.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FrameBlast.Abilities
{
    /// <summary>
    /// 写真のモード。構えている間に SwitchMode を押すと、「ふつう」と、手に入れた能力（CameraAbilityData.IsMode）を順に切り替える。
    /// 能力は、そのモードで撮った写真にだけ乗る。属性の反応のように、いつでも働く能力はモードにならない。
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PlayerAbilities), typeof(PlayerAim))]
    public class PhotoModes : MonoBehaviour
    {
        [Tooltip("InputSystem_Actions の Player/SwitchMode")]
        [SerializeField] InputActionReference switchAction;

        readonly List<CameraAbilityData> available = new List<CameraAbilityData>();
        PlayerAbilities abilities;
        PlayerAim aim;

        /// <summary>今シーンにいるプレイヤーのモード。いなければ null</summary>
        public static PhotoModes Current { get; private set; }

        /// <summary>自分で切り替えたとき</summary>
        public event Action Switched;
        /// <summary>選べるモードが変わったとき</summary>
        public event Action AvailableChanged;

        /// <summary>今のモード。「ふつう」なら null</summary>
        public CameraAbilityData Mode { get; private set; }

        /// <summary>「ふつう」のほかに選べるモード（手に入れた順）</summary>
        public IReadOnlyList<CameraAbilityData> Available => available;

        public InputAction SwitchAction => switchAction.action;

        void Awake()
        {
            abilities = GetComponent<PlayerAbilities>();
            aim = GetComponent<PlayerAim>();
            Refresh();
        }

        void OnEnable()
        {
            Current = this;
            switchAction.action.Enable();
            abilities.Changed += Refresh;
            abilities.Unlocked += Select;
        }

        void OnDisable()
        {
            if (Current == this) Current = null;
            abilities.Changed -= Refresh;
            abilities.Unlocked -= Select;
        }

        /// <summary>今、required のモードにしているか。required が null なら、いつでも true</summary>
        public static bool IsUsing(CameraAbilityData required)
        {
            return required == null || (Current != null && Current.Mode == required);
        }

        /// <summary>モードを選ぶ。null なら「ふつう」。持っていない能力や、モードにならない能力なら何もしない</summary>
        public void Select(CameraAbilityData mode)
        {
            if (mode == null || available.Contains(mode)) Mode = mode;
        }

        void Update()
        {
            if (!aim.IsAiming || available.Count == 0) return;
            if (!switchAction.action.WasPressedThisFrame()) return;
            int next = available.IndexOf(Mode) + 1;
            Mode = next < available.Count ? available[next] : null;
            Switched?.Invoke();
        }

        void Refresh()
        {
            available.Clear();
            abilities.CollectModes(available);
            if (!available.Contains(Mode)) Mode = null;
            AvailableChanged?.Invoke();
        }
    }
}
