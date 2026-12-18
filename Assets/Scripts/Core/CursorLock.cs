using UnityEngine;
using UnityEngine.InputSystem;

namespace FrameBlast.Core
{
    /// <summary>
    /// マウスカーソルを画面中央に固定して隠す。
    /// ・始まったら固定する
    /// ・Esc で解除する（カーソルが出て、見回しが止まる）
    /// ・解除中に画面をクリックすると、また固定する
    /// ・ウィンドウを離れて戻ってきたときも、固定していたなら固定し直す
    /// あとでポーズメニューを作ったら、Esc はそちらに任せて、ここからは SetLocked を呼ぶ形にする。
    /// </summary>
    public class CursorLock : MonoBehaviour
    {
        [Tooltip("始まったときにカーソルを固定するか")]
        [SerializeField] bool lockOnStart = true;

        [Tooltip("カーソルを解除している間は止めておく入力（InputSystem_Actions の Player/Look）。解除中にマウスを動かしても、カメラが回らないようにする")]
        [SerializeField] InputActionReference lookAction;

        bool wantsLocked;

        /// <summary>カーソルを固定しているか</summary>
        public bool IsLocked => wantsLocked;

        void Start()
        {
            SetLocked(lockOnStart);
        }

        void OnDisable()
        {
            SetLocked(false);
        }

        void Update()
        {
            Keyboard keyboard = Keyboard.current;
            Mouse mouse = Mouse.current;

            if (wantsLocked && keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
            {
                SetLocked(false);
            }
            else if (!wantsLocked && mouse != null && WasAnyButtonPressed(mouse))
            {
                SetLocked(true);
            }
            else if (wantsLocked && Cursor.lockState != CursorLockMode.Locked)
            {
                // エディターの Esc やウィンドウの切り替えで、外から解除されたとき
                SetLocked(false);
            }

            // ほかのスクリプト（Cinemachine など）が見回しの入力を有効に戻しても、解除中は止めておく
            if (!wantsLocked && lookAction != null && lookAction.action.enabled) lookAction.action.Disable();
        }

        void OnApplicationFocus(bool hasFocus)
        {
            if (hasFocus && wantsLocked) Apply();
        }

        /// <summary>カーソルを固定する／解除する</summary>
        public void SetLocked(bool locked)
        {
            wantsLocked = locked;
            Apply();
        }

        void Apply()
        {
            Cursor.lockState = wantsLocked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !wantsLocked;

            if (lookAction == null) return;
            if (wantsLocked) lookAction.action.Enable();
            else lookAction.action.Disable();
        }

        static bool WasAnyButtonPressed(Mouse mouse)
        {
            return mouse.leftButton.wasPressedThisFrame
                || mouse.rightButton.wasPressedThisFrame
                || mouse.middleButton.wasPressedThisFrame;
        }
    }
}
