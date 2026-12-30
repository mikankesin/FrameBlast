using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace FrameBlast.UI
{
    /// <summary>
    /// マウスを使わずに、写真の上で動かす（スティックや矢印キー）。
    /// 動かしている間は、ボタンの選択が動かないように止めておく。決定かキャンセルで終わる。
    /// </summary>
    public class DecoMover : MonoBehaviour
    {
        [Tooltip("InputSystem_Actions の UI/Navigate")]
        [SerializeField] InputActionReference moveAction;
        [Tooltip("InputSystem_Actions の UI/Submit")]
        [SerializeField] InputActionReference submitAction;
        [Tooltip("InputSystem_Actions の UI/Cancel")]
        [SerializeField] InputActionReference cancelAction;
        [Tooltip("動く速さ（写真の縦を 1 として、1 秒に）")]
        [SerializeField, Min(0.05f)] float speed = 0.55f;

        bool draws;
        bool wasPressed;
        int startFrame;
        int endFrame = -1;

        public bool IsMoving { get; private set; }
        /// <summary>動かしているか、このフレームに終わったところか。その間は、キャンセルで画面を閉じない</summary>
        public bool UsesCancel => IsMoving || endFrame == Time.frameCount;

        /// <summary>動かした向きと量（写真の縦を 1 として）</summary>
        public event Action<Vector2> Moved;
        /// <summary>ペンのとき、決定を押した・離したとき</summary>
        public event Action<bool> PenChanged;
        public event Action Ended;

        /// <param name="draws">ペンか。決定を押している間、線を引く</param>
        public void Begin(bool draws)
        {
            this.draws = draws;
            IsMoving = true;
            wasPressed = false;
            startFrame = Time.frameCount;
            if (EventSystem.current != null) EventSystem.current.sendNavigationEvents = false;
        }

        public void End()
        {
            if (!IsMoving) return;
            if (wasPressed) PenChanged?.Invoke(false);
            wasPressed = false;
            IsMoving = false;
            endFrame = Time.frameCount;
            if (EventSystem.current != null) EventSystem.current.sendNavigationEvents = true;
            Ended?.Invoke();
        }

        void OnDisable() => End();

        void Update()
        {
            if (!IsMoving || Time.frameCount == startFrame) return;
            if (cancelAction.action.WasPressedThisFrame() || (!draws && submitAction.action.WasPressedThisFrame()))
            {
                End();
                return;
            }
            if (draws)
            {
                // 始めたときの決定を押したままなら、一度離すまで待つ
                bool pressed = wasPressed ? submitAction.action.IsPressed() : submitAction.action.WasPressedThisFrame();
                if (pressed != wasPressed) PenChanged?.Invoke(pressed);
                wasPressed = pressed;
            }
            Vector2 move = Vector2.ClampMagnitude(moveAction.action.ReadValue<Vector2>(), 1f);
            if (move != Vector2.zero) Moved?.Invoke(move * (speed * Time.unscaledDeltaTime));
        }
    }
}
