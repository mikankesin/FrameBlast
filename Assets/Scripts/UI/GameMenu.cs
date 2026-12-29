using FrameBlast.Core;
using FrameBlast.Player;
using FrameBlast.Saving;
using FrameBlast.Story;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>
    /// 開いている間、時間を止め、プレイヤーの操作を切り、カーソルを出すメニューの共通部分。
    /// 一度に開けるのは 1 つだけ。
    /// </summary>
    public abstract class GameMenu : MonoBehaviour
    {
        static GameMenu current;
        static int closedFrame = -1;

        [Tooltip("InputSystem_Actions の UI/Cancel（閉じる）")]
        [SerializeField] InputActionReference cancelAction;
        [Tooltip("Player の操作のどれか 1 つ。開いている間、この操作が入っている Player マップを止める")]
        [SerializeField] InputActionReference anyPlayerAction;

        [Header("参照")]
        [SerializeField] GameObject panel;
        [Tooltip("ふだんの画面表示（手札・照準など）。開いている間は隠す")]
        [SerializeField] Canvas hud;
        [Tooltip("右上の閉じるボタン。なければ空のまま")]
        [SerializeField] Button closeButton;
        [SerializeField] protected UiSoundSet sounds;

        CursorLock cursorLock;
        float timeScaleBefore = 1f;

        public bool IsOpen => current == this;

        /// <summary>今開けるか。閉じたのと同じフレームには開かない（閉じるボタンで、別のメニューが開かないように）。倒れている間・物語の場面の間も開かない</summary>
        protected static bool CanOpen => current == null && closedFrame != Time.frameCount && !PlayerDefeat.InProgress && !Cutscene.InProgress;

        protected bool CancelPressed => cancelAction.action.WasPressedThisFrame();

        protected virtual void Awake()
        {
            panel.SetActive(false);
            if (closeButton != null) closeButton.onClick.AddListener(Close);
            // カーソルの固定はシーン側にあるので、プレハブからはつなげない
            cursorLock = FindFirstObjectByType<CursorLock>();
        }

        protected virtual void OnEnable()
        {
            cancelAction.action.Enable();
        }

        protected virtual void OnDisable()
        {
            if (IsOpen) CloseSilently();
        }

        /// <summary>開いている間、毎フレーム呼ぶ。Cinemachine などが見回しの入力を有効に戻しても、止めておく</summary>
        protected void KeepPlayerStopped()
        {
            if (anyPlayerAction.action.actionMap.enabled) anyPlayerAction.action.actionMap.Disable();
        }

        protected void Open()
        {
            current = this;
            timeScaleBefore = Time.timeScale;
            Time.timeScale = 0f;
            if (cursorLock != null) cursorLock.enabled = false;
            anyPlayerAction.action.actionMap.Disable();
            if (hud != null) hud.enabled = false;
            panel.SetActive(true);
            sounds.Play(UiSound.Open);
        }

        protected void Close()
        {
            sounds.Play(UiSound.Cancel);
            CloseSilently();
        }

        void CloseSilently()
        {
            current = null;
            closedFrame = Time.frameCount;
            Time.timeScale = timeScaleBefore;
            panel.SetActive(false);
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
            if (hud != null) hud.enabled = true;
            anyPlayerAction.action.actionMap.Enable();
            if (GameSaver.Current != null) GameSaver.Current.SaveNow();
            if (cursorLock == null) return;
            cursorLock.enabled = true;
            cursorLock.SetLocked(true);
        }
    }
}
