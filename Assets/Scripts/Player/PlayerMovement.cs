using UnityEngine;
using UnityEngine.InputSystem;

namespace FrameBlast.Player
{
    /// <summary>
    /// プレイヤーを歩かせる。
    /// ・入力（Move）の向きを、カメラから見た向きに直して進む
    /// ・進む方向へ体をなめらかに回す
    /// ・重力で落ち、地面に立つ
    /// ・Sprint でダッシュする（キーボードは押している間、ゲームパッドは押したら止まるまで）
    /// 当たり判定と段差・坂の処理は CharacterController に任せる。
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMovement : MonoBehaviour
    {
        [Header("入力")]
        [Tooltip("InputSystem_Actions の Player/Move")]
        [SerializeField] InputActionReference moveAction;
        [Tooltip("InputSystem_Actions の Player/Sprint")]
        [SerializeField] InputActionReference sprintAction;

        [Header("移動")]
        [Tooltip("ふだんの最高速度（m/秒）")]
        [SerializeField, Min(0f)] float moveSpeed = 4.5f;
        [Tooltip("ダッシュ中の最高速度（m/秒）")]
        [SerializeField, Min(0f)] float dashSpeed = 7.5f;
        [Tooltip("速度が変わる速さ（m/秒²）。大きいほどキビキビ、小さいほどぬるっと動く")]
        [SerializeField, Min(0.01f)] float acceleration = 60f;
        [Tooltip("体が向きを変える速さ（度/秒）")]
        [SerializeField, Min(0f)] float turnSpeed = 1080f;

        [Header("重力")]
        [Tooltip("重力の強さ（m/秒²）。現実は 9.8 だが、ゲームでは強めのほうが気持ちいい")]
        [SerializeField, Min(0f)] float gravity = 20f;
        [Tooltip("落ちる速さの上限（m/秒）")]
        [SerializeField, Min(0f)] float maxFallSpeed = 40f;
        [Tooltip("地面にいる間も少し下へ押し付ける速さ（m/秒）。下り坂や階段で浮かないようにする")]
        [SerializeField, Min(0f)] float groundStickSpeed = 2f;

        [Header("参照")]
        [Tooltip("移動の向きの基準にするカメラ。空ならメインカメラを使う")]
        [SerializeField] Transform cameraTransform;

        CharacterController controller;
        Vector3 horizontalVelocity;
        float verticalVelocity;
        bool isDashing;
        bool dashLatched;

        /// <summary>今の水平方向の速度（アニメーションの切り替えに使う）</summary>
        public Vector3 HorizontalVelocity => horizontalVelocity;

        /// <summary>ダッシュ中か</summary>
        public bool IsDashing => isDashing;

        /// <summary>地面に立っているか</summary>
        public bool IsGrounded => controller.isGrounded;

        void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        void OnEnable()
        {
            // プロジェクト全体の入力は最初から有効だが、念のため有効にしておく
            if (moveAction != null) moveAction.action.Enable();
            if (sprintAction != null) sprintAction.action.Enable();
        }

        void OnDisable()
        {
            isDashing = false;
            dashLatched = false;
        }

        void Update()
        {
            Vector3 direction = GetMoveDirection();
            UpdateDash(direction);

            Vector3 targetVelocity = direction * (isDashing ? dashSpeed : moveSpeed);

            horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, targetVelocity, acceleration * Time.deltaTime);
            TurnTowards(targetVelocity);
            UpdateGravity();

            Vector3 velocity = horizontalVelocity + Vector3.up * verticalVelocity;
            controller.Move(velocity * Time.deltaTime);
        }

        /// <summary>
        /// 入力をカメラから見た向きに直す。
        /// 上下の傾きは無視して、カメラの左右の向き（Y 軸の回転）だけを使う。
        /// 長さは 0〜1（スティックを半分倒せば半分の速さ）。
        /// </summary>
        Vector3 GetMoveDirection()
        {
            Vector2 input = moveAction != null ? moveAction.action.ReadValue<Vector2>() : Vector2.zero;
            Vector3 direction = new Vector3(input.x, 0f, input.y);

            Transform view = cameraTransform != null ? cameraTransform : (Camera.main != null ? Camera.main.transform : null);
            if (view != null) direction = Quaternion.Euler(0f, view.eulerAngles.y, 0f) * direction;

            return Vector3.ClampMagnitude(direction, 1f);
        }

        /// <summary>
        /// ダッシュするかを決める。
        /// ・キーボード：Sprint を押している間だけダッシュ
        /// ・ゲームパッド：Sprint（左スティック押し込み）を押したら、止まるまでダッシュが続く
        /// どちらも、移動の入力がないときはダッシュしない。
        /// </summary>
        void UpdateDash(Vector3 direction)
        {
            bool moving = direction.sqrMagnitude > 0.01f;
            if (sprintAction == null || !moving)
            {
                isDashing = false;
                dashLatched = false;
                return;
            }

            InputAction sprint = sprintAction.action;
            if (sprint.WasPressedThisFrame() && sprint.activeControl != null && sprint.activeControl.device is Gamepad)
                dashLatched = true;

            isDashing = dashLatched || sprint.IsPressed();
        }

        /// <summary>進みたい方向へ、決まった速さで体を回す</summary>
        void TurnTowards(Vector3 direction)
        {
            if (direction.sqrMagnitude < 0.0001f) return;
            Quaternion target = Quaternion.LookRotation(direction, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, target, turnSpeed * Time.deltaTime);
        }

        /// <summary>地面にいる間は軽く押し付け、空中では重力で加速する</summary>
        void UpdateGravity()
        {
            if (controller.isGrounded && verticalVelocity <= 0f)
            {
                verticalVelocity = -groundStickSpeed;
                return;
            }
            verticalVelocity = Mathf.Max(verticalVelocity - gravity * Time.deltaTime, -maxFallSpeed);
        }
    }
}
