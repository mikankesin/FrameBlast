using System;
using System.Collections.Generic;
using FrameBlast.Photography;
using FrameBlast.Player;
using FrameBlast.Settings;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FrameBlast.Abilities
{
    /// <summary>
    /// 写真のモード。構えている間にホイール（Next・Previous）か SwitchMode で、「ふつう」と、手に入れた能力（CameraAbilityData.IsMode）を切り替える。
    /// 能力は、そのモードで撮った写真にだけ乗る。1 枚撮ると「ふつう」に戻る（設定で、戻さないようにもできる）。属性の反応のように、いつでも働く能力はモードにならない。
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PlayerAbilities), typeof(PlayerAim), typeof(PhotoCamera))]
    public class PhotoModes : MonoBehaviour
    {
        [Tooltip("InputSystem_Actions の Player/SwitchMode")]
        [SerializeField] InputActionReference switchAction;
        [Tooltip("InputSystem_Actions の Player/Previous（前のモード）。構えていないときは、手札を選ぶのに使う")]
        [SerializeField] InputActionReference previousAction;
        [Tooltip("InputSystem_Actions の Player/Next（次のモード）")]
        [SerializeField] InputActionReference nextAction;

        readonly List<CameraAbilityData> available = new List<CameraAbilityData>();
        PlayerAbilities abilities;
        PlayerAim aim;
        PhotoCamera photoCamera;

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

        /// <summary>切り替えるのに、主に使う操作（ホイール）</summary>
        public InputAction SwitchAction => nextAction.action;

        /// <summary>今、ホイールでモードを選べるか。この間は、手札を選ばない</summary>
        public bool IsChoosing => aim.IsAiming && available.Count > 0;

        void Awake()
        {
            abilities = GetComponent<PlayerAbilities>();
            aim = GetComponent<PlayerAim>();
            photoCamera = GetComponent<PhotoCamera>();
            Refresh();
        }

        void OnEnable()
        {
            Current = this;
            switchAction.action.Enable();
            abilities.Changed += Refresh;
            abilities.Unlocked += Select;
            photoCamera.PhotoTaken += OnPhotoTaken;
        }

        void OnDisable()
        {
            if (Current == this) Current = null;
            abilities.Changed -= Refresh;
            abilities.Unlocked -= Select;
            photoCamera.PhotoTaken -= OnPhotoTaken;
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
            if (!IsChoosing) return;
            if (switchAction.action.WasPressedThisFrame() || nextAction.action.WasPressedThisFrame()) Step(1);
            else if (previousAction.action.WasPressedThisFrame()) Step(-1);
        }

        /// <summary>となりのモードにする。端まで行ったら反対の端へ</summary>
        void Step(int offset)
        {
            int count = available.Count + 1;
            // 0 は「ふつう」。そのあとは available の順
            int next = (available.IndexOf(Mode) + 1 + offset + count) % count;
            Mode = next > 0 ? available[next - 1] : null;
            Switched?.Invoke();
        }

        void OnPhotoTaken(Photo photo)
        {
            if (GameSettings.Current.returnsToNormalMode) Mode = null;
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
