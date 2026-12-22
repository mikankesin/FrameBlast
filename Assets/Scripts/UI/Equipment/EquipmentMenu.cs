using UnityEngine;
using UnityEngine.InputSystem;

namespace FrameBlast.UI
{
    /// <summary>いつでも開けるメニュー（装備・合成・持ち物）を開け閉めする</summary>
    public class EquipmentMenu : PauseMenu
    {
        [Header("入力")]
        [Tooltip("InputSystem_Actions の UI/Equipment（開く・閉じる）")]
        [SerializeField] InputActionReference toggleAction;
        [Tooltip("InputSystem_Actions の UI/Inventory（持ち物のページを開く・閉じる）")]
        [SerializeField] InputActionReference inventoryAction;

        [Header("ページ")]
        [SerializeField] MenuPages pages;
        [Tooltip("持ち物のページ")]
        [SerializeField] GameObject inventoryPage;

        protected override void OnEnable()
        {
            base.OnEnable();
            toggleAction.action.Enable();
            inventoryAction.action.Enable();
        }

        // CursorLock が同じフレームの Esc を先に見終わるように、LateUpdate で切り替える
        void LateUpdate()
        {
            if (!IsOpen)
            {
                if (!CanOpen) return;
                if (toggleAction.action.WasPressedThisFrame())
                {
                    Open();
                }
                else if (inventoryAction.action.WasPressedThisFrame())
                {
                    pages.Open(inventoryPage);
                    Open();
                }
                return;
            }

            bool inventoryPressed = inventoryAction.action.WasPressedThisFrame();
            if (inventoryPressed && !pages.IsShowing(inventoryPage))
            {
                pages.Open(inventoryPage);
                return;
            }

            if (inventoryPressed || toggleAction.action.WasPressedThisFrame() || CancelPressed)
            {
                Close();
                return;
            }
            KeepPlayerStopped();
        }
    }
}
