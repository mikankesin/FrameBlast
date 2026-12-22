using FrameBlast.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FrameBlast.UI
{
    /// <summary>
    /// メニュー（装備・合成・持ち物）を開け閉めする。
    /// 開いている間は、時間を止め、プレイヤーの操作を切り、カーソルを出す。
    /// </summary>
    public class EquipmentMenu : MonoBehaviour
    {
        [Header("入力")]
        [Tooltip("InputSystem_Actions の UI/Equipment（開く・閉じる）")]
        [SerializeField] InputActionReference toggleAction;
        [Tooltip("InputSystem_Actions の UI/Inventory（持ち物のページを開く・閉じる）")]
        [SerializeField] InputActionReference inventoryAction;
        [Tooltip("InputSystem_Actions の UI/Cancel（閉じる）")]
        [SerializeField] InputActionReference cancelAction;
        [Tooltip("Player の操作のどれか 1 つ。開いている間、この操作が入っている Player マップを止める")]
        [SerializeField] InputActionReference anyPlayerAction;

        [Header("参照")]
        [SerializeField] GameObject panel;
        [SerializeField] MenuPages pages;
        [Tooltip("持ち物のページ")]
        [SerializeField] GameObject inventoryPage;
        [Tooltip("ふだんの画面表示（手札・照準など）。開いている間は隠す")]
        [SerializeField] Canvas hud;

        CursorLock cursorLock;
        float timeScaleBefore = 1f;

        public bool IsOpen { get; private set; }

        void Awake()
        {
            panel.SetActive(false);
            // カーソルの固定はシーン側にあるので、プレハブからはつなげない
            cursorLock = FindFirstObjectByType<CursorLock>();
        }

        void OnEnable()
        {
            toggleAction.action.Enable();
            inventoryAction.action.Enable();
            cancelAction.action.Enable();
        }

        void OnDisable()
        {
            if (IsOpen) Close();
        }

        // CursorLock が同じフレームの Esc を先に見終わるように、LateUpdate で切り替える
        void LateUpdate()
        {
            if (!IsOpen)
            {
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

            if (inventoryPressed || toggleAction.action.WasPressedThisFrame() || cancelAction.action.WasPressedThisFrame())
            {
                Close();
                return;
            }

            // Cinemachine などが見回しの入力を有効に戻しても、開いている間は止めておく
            if (anyPlayerAction.action.actionMap.enabled) anyPlayerAction.action.actionMap.Disable();
        }

        void Open()
        {
            IsOpen = true;
            timeScaleBefore = Time.timeScale;
            Time.timeScale = 0f;
            if (cursorLock != null) cursorLock.enabled = false;
            anyPlayerAction.action.actionMap.Disable();
            if (hud != null) hud.enabled = false;
            panel.SetActive(true);
        }

        void Close()
        {
            IsOpen = false;
            Time.timeScale = timeScaleBefore;
            panel.SetActive(false);
            if (hud != null) hud.enabled = true;
            anyPlayerAction.action.actionMap.Enable();
            if (cursorLock == null) return;
            cursorLock.enabled = true;
            cursorLock.SetLocked(true);
        }
    }
}
