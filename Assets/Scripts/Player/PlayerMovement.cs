using System;
using FrameBlast.Equipment;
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
    /// ・Jump でジャンプする（ボタンを早く離すと低く跳ぶ）
    /// ・Dodge で入力した方向へすばやく回避する（地上のみ）
    /// ・構え中（SetAimMode）は、カメラの向きに体を合わせ、ゆっくり歩く（ダッシュしない）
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
        [Tooltip("InputSystem_Actions の Player/Jump")]
        [SerializeField] InputActionReference jumpAction;
        [Tooltip("InputSystem_Actions の Player/Dodge")]
        [SerializeField] InputActionReference dodgeAction;

        [Header("移動")]
        [Tooltip("ふだんの最高速度（m/秒）")]
        [SerializeField, Min(0f)] float moveSpeed = 4.5f;
        [Tooltip("ダッシュ中の最高速度（m/秒）")]
        [SerializeField, Min(0f)] float dashSpeed = 7.5f;
        [Tooltip("構えている間の最高速度（m/秒）")]
        [SerializeField, Min(0f)] float aimMoveSpeed = 2.5f;
        [Tooltip("速度が変わる速さ（m/秒²）。大きいほどキビキビ、小さいほどぬるっと動く")]
        [SerializeField, Min(0.01f)] float acceleration = 60f;
        [Tooltip("体が向きを変える速さ（度/秒）")]
        [SerializeField, Min(0f)] float turnSpeed = 1080f;

        [Header("ジャンプ")]
        [Tooltip("ボタンを押し続けたときに跳べる高さ（m）")]
        [SerializeField, Min(0f)] float jumpHeight = 1.2f;
        [Tooltip("上昇中にボタンを離したとき、重力を何倍にするか。大きいほど、早く離したときに低く跳ぶ")]
        [SerializeField, Min(1f)] float releasedJumpGravityMultiplier = 2.5f;
        [Tooltip("足場から落ちた直後でも、ジャンプを受け付ける時間（秒）。崖ギリギリで押しても跳べるようにする")]
        [SerializeField, Min(0f)] float coyoteTime = 0.12f;
        [Tooltip("着地の少し前に押したジャンプを覚えておく時間（秒）。着地した瞬間に跳ぶ")]
        [SerializeField, Min(0f)] float jumpBufferTime = 0.12f;

        [Header("回避")]
        [Tooltip("1 回の回避で進む距離（m）")]
        [SerializeField, Min(0f)] float dodgeDistance = 3.5f;
        [Tooltip("回避にかかる時間（秒）。最初が一番速く、だんだん遅くなって止まる")]
        [SerializeField, Min(0.05f)] float dodgeDuration = 0.6f;
        [Tooltip("回避が終わってから、次の回避ができるまでの時間（秒）")]
        [SerializeField, Min(0f)] float dodgeCooldown = 0.3f;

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
        PlayerStats stats;
        Vector3 horizontalVelocity;
        Vector3 dragVelocity;
        float verticalVelocity;
        bool isDashing;
        bool dashLatched;
        bool isJumping;
        /// <summary>前のフレームで、下り坂から足が離れないように、強く押し付けていたか</summary>
        bool isStuckToGround;
        float lastGroundedTime = float.NegativeInfinity;
        float lastJumpPressedTime = float.NegativeInfinity;
        bool isDodging;
        Vector3 dodgeDirection;
        float dodgeElapsed;
        float currentDodgeDistance;
        float lastDodgeEndTime = float.NegativeInfinity;
        bool isAimMode;
        Vector3 chargeVelocity;
        float chargeRemaining;
        bool wasAirborne;

        /// <summary>ジャンプしたとき</summary>
        public event Action Jumped;
        /// <summary>空中から地面に着いたとき。落ちてきた速さ（m/秒）を渡す</summary>
        public event Action<float> Landed;
        /// <summary>回避を始めたとき</summary>
        public event Action Dodged;

        /// <summary>今の水平方向の速度（アニメーションの切り替えに使う）</summary>
        public Vector3 HorizontalVelocity => horizontalVelocity;

        /// <summary>今の上下方向の速度（上が正）</summary>
        public float VerticalVelocity => verticalVelocity;

        /// <summary>ジャンプした瞬間の上向きの速さ（m/秒）。jumpHeight と gravity から決まる</summary>
        public float JumpSpeed => Mathf.Sqrt(2f * gravity * jumpHeight);

        /// <summary>ダッシュ中か</summary>
        public bool IsDashing => isDashing;

        /// <summary>このフレームで、ダッシュのボタンを押したか（構えている間も分かる）</summary>
        public bool DashPressed => sprintAction != null && sprintAction.action.WasPressedThisFrame();

        /// <summary>構え中の動き方になっているか</summary>
        public bool IsAimMode => isAimMode;

        /// <summary>回避中か（あとで無敵時間などに使う）</summary>
        public bool IsDodging => isDodging;

        /// <summary>スキルなどで突進しているか。この間は操作できない</summary>
        public bool IsCharging => chargeRemaining > 0f;

        /// <summary>回避の進み具合（0＝始まり、1＝終わり）。回避中でないときは 0</summary>
        public float DodgeProgress => isDodging ? Mathf.Clamp01(dodgeElapsed / dodgeDuration) : 0f;

        /// <summary>地面に立っているか（CharacterController の判定そのまま）</summary>
        public bool IsGrounded => controller.isGrounded;

        /// <summary>
        /// 空中にいるか（アニメーション用）。
        /// ジャンプしたときはすぐ、足場から落ちたときは coyoteTime を過ぎてから空中とみなす。
        /// 階段を下りるときの、ほんの一瞬の浮きでは空中にならない。
        /// </summary>
        public bool IsAirborne => !controller.isGrounded && (isJumping || Time.time - lastGroundedTime > coyoteTime);

        void Awake()
        {
            controller = GetComponent<CharacterController>();
            stats = GetComponent<PlayerStats>();
        }

        /// <summary>
        /// 構え中の動き方に切り替える（PlayerAim から呼ぶ）。
        /// 構え中は体をカメラの向きに合わせ、aimMoveSpeed で歩き、ダッシュしない。
        /// </summary>
        public void SetAimMode(bool aiming)
        {
            isAimMode = aiming;
            if (aiming)
            {
                isDashing = false;
                dashLatched = false;
            }
        }

        /// <summary>direction へ、決まった距離と時間で突進する</summary>
        public void StartCharge(Vector3 direction, float distance, float duration)
        {
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.0001f || duration <= 0f) return;
            Face(direction);
            chargeVelocity = direction.normalized * (distance / duration);
            chargeRemaining = duration;
        }

        /// <summary>position へ、すぐに移す（セーブの続きから始めるとき）。動きは止まる</summary>
        public void Teleport(Vector3 position, float yaw)
        {
            // CharacterController が付いたままだと、元の場所に戻されてしまう
            controller.enabled = false;
            transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
            controller.enabled = true;
            horizontalVelocity = Vector3.zero;
            verticalVelocity = 0f;
        }

        /// <summary>すぐに direction の方を向く（上下は無視する）</summary>
        public void Face(Vector3 direction)
        {
            direction.y = 0f;
            if (direction.sqrMagnitude > 0.0001f) transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
        }

        void OnEnable()
        {
            // プロジェクト全体の入力は最初から有効だが、念のため有効にしておく
            if (moveAction != null) moveAction.action.Enable();
            if (sprintAction != null) sprintAction.action.Enable();
            if (jumpAction != null) jumpAction.action.Enable();
            if (dodgeAction != null) dodgeAction.action.Enable();
        }

        void OnDisable()
        {
            isDashing = false;
            dashLatched = false;
            isJumping = false;
            lastJumpPressedTime = float.NegativeInfinity;
            isDodging = false;
            chargeRemaining = 0f;
        }

        void Update()
        {
            if (controller.isGrounded)
            {
                lastGroundedTime = Time.time;
                if (verticalVelocity <= 0f) isJumping = false;
                if (wasAirborne) Landed?.Invoke(-verticalVelocity);
                wasAirborne = false;
            }
            else if (IsAirborne)
            {
                wasAirborne = true;
            }

            Vector3 direction = GetMoveDirection();
            UpdateDash(direction);

            if (!isDodging && !IsCharging) TryStartDodge(direction);

            if (IsCharging)
            {
                UpdateCharge();
            }
            else if (isDodging)
            {
                UpdateDodge();
            }
            else
            {
                Vector3 targetVelocity = direction * CurrentMaxSpeed();
                horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, targetVelocity, acceleration * Time.deltaTime);

                // 構え中はカメラと同じ向き、ふだんは進む方向へ体を向ける
                if (isAimMode) transform.rotation = GetViewYaw();
                else TurnTowards(targetVelocity);
            }

            UpdateJump(!isDodging && !IsCharging);
            UpdateGravity();

            Vector3 velocity = horizontalVelocity + dragVelocity + Vector3.up * verticalVelocity;
            dragVelocity = Vector3.zero;
            CollisionFlags hits = controller.Move(velocity * Time.deltaTime);

            // 天井に頭をぶつけたら、上昇をやめて落ち始める
            if ((hits & CollisionFlags.Above) != 0 && verticalVelocity > 0f) verticalVelocity = 0f;
        }

        /// <summary>このフレームの間だけ、velocity の速さで引っぱる（吸い込みの渦など）。続けるには、毎フレーム呼ぶ</summary>
        public void Drag(Vector3 velocity) => dragVelocity += velocity;

        /// <summary>
        /// 入力をカメラから見た向きに直す。
        /// 上下の傾きは無視して、カメラの左右の向き（Y 軸の回転）だけを使う。
        /// 長さは 0〜1（スティックを半分倒せば半分の速さ）。
        /// </summary>
        Vector3 GetMoveDirection()
        {
            Vector2 input = moveAction != null ? moveAction.action.ReadValue<Vector2>() : Vector2.zero;
            Vector3 direction = GetViewYaw() * new Vector3(input.x, 0f, input.y);
            return Vector3.ClampMagnitude(direction, 1f);
        }

        /// <summary>カメラの左右の向き（Y 軸の回転だけ）。カメラがなければ今の体の向き</summary>
        Quaternion GetViewYaw()
        {
            Transform view = cameraTransform != null ? cameraTransform : (Camera.main != null ? Camera.main.transform : null);
            return view != null ? Quaternion.Euler(0f, view.eulerAngles.y, 0f) : transform.rotation;
        }

        /// <summary>今の状態での最高速度（構え中 → ダッシュ中 → ふだん の順に決める）</summary>
        float CurrentMaxSpeed()
        {
            float speed = isAimMode ? aimMoveSpeed * StatMultiplier(PlayerStat.AimSpeed) : isDashing ? dashSpeed : moveSpeed;
            return speed * StatMultiplier(PlayerStat.Speed);
        }

        /// <summary>装備による倍率</summary>
        float StatMultiplier(PlayerStat stat) => stats != null ? stats.Current.Multiplier(stat) : 1f;

        /// <summary>
        /// ダッシュするかを決める。
        /// ・キーボード：Sprint を押している間だけダッシュ
        /// ・ゲームパッド：Sprint（左スティック押し込み）を押したら、止まるまでダッシュが続く
        /// どちらも、移動の入力がないときはダッシュしない。
        /// </summary>
        void UpdateDash(Vector3 direction)
        {
            bool moving = direction.sqrMagnitude > 0.01f;
            if (sprintAction == null || !moving || isAimMode)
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

        /// <summary>
        /// ジャンプするかを決める。
        /// ・押したことを jumpBufferTime の間だけ覚えておく（着地の少し前に押しても跳べる）
        /// ・地面にいるか、足場から落ちて coyoteTime 以内なら跳べる
        /// ・一度跳んだら、着地するまでもう跳べない
        /// ・allowed が false の間（回避中など）は跳ばないが、押したことは覚えておく
        /// </summary>
        void UpdateJump(bool allowed)
        {
            if (jumpAction == null) return;

            if (jumpAction.action.WasPressedThisFrame()) lastJumpPressedTime = Time.time;

            bool requested = Time.time - lastJumpPressedTime <= jumpBufferTime;
            bool canJump = allowed && !isJumping && Time.time - lastGroundedTime <= coyoteTime;
            if (!requested || !canJump) return;

            verticalVelocity = JumpSpeed;
            isJumping = true;
            lastJumpPressedTime = float.NegativeInfinity;
            Jumped?.Invoke();
        }

        /// <summary>
        /// Dodge が押されたら回避を始める。
        /// ・地上にいて、前の回避から dodgeCooldown 以上たっているときだけ
        /// ・移動の入力があればその方向、なければ今向いている方向へ
        /// ・体はすぐに回避の方向へ向ける
        /// </summary>
        void TryStartDodge(Vector3 direction)
        {
            if (dodgeAction == null || !dodgeAction.action.WasPressedThisFrame()) return;
            if (IsAirborne || Time.time - lastDodgeEndTime < dodgeCooldown) return;

            dodgeDirection = direction.sqrMagnitude > 0.01f ? direction.normalized : transform.forward;
            dodgeElapsed = 0f;
            currentDodgeDistance = dodgeDistance * StatMultiplier(PlayerStat.DodgeDistance);
            isDodging = true;
            transform.rotation = Quaternion.LookRotation(dodgeDirection, Vector3.up);
            Dodged?.Invoke();
        }

        /// <summary>
        /// 回避中の速さを決める。
        /// 最初は平均の 2 倍の速さで飛び出し、まっすぐ減速して dodgeDuration で止まる
        /// （この減り方だと、進む距離がちょうど currentDodgeDistance になる）。
        /// </summary>
        void UpdateDodge()
        {
            dodgeElapsed += Time.deltaTime;
            float t = Mathf.Clamp01(dodgeElapsed / dodgeDuration);
            float speed = 2f * currentDodgeDistance / dodgeDuration * (1f - t);
            horizontalVelocity = dodgeDirection * speed;

            if (t >= 1f)
            {
                isDodging = false;
                lastDodgeEndTime = Time.time;
            }
        }

        /// <summary>突進中の速さを決める。最後のフレームは残りの時間の分だけ進み、いつも同じ距離で終わる</summary>
        void UpdateCharge()
        {
            float step = Mathf.Min(Time.deltaTime, chargeRemaining);
            horizontalVelocity = Time.deltaTime > 0f ? chargeVelocity * (step / Time.deltaTime) : Vector3.zero;
            chargeRemaining -= step;
        }

        /// <summary>進みたい方向へ、決まった速さで体を回す</summary>
        void TurnTowards(Vector3 direction)
        {
            if (direction.sqrMagnitude < 0.0001f) return;
            Quaternion target = Quaternion.LookRotation(direction, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, target, turnSpeed * Time.deltaTime);
        }

        /// <summary>
        /// 地面にいる間は押し付け、空中では重力で加速する。
        /// 押し付ける速さは、進む速さに合わせる（45 度の下り坂でも、足が離れない）。段から踏み外したら、軽い押し付けに戻してから落とす。
        /// ジャンプの上昇中にボタンを離していたら、重力を強くして早めに落とす。
        /// </summary>
        void UpdateGravity()
        {
            if (controller.isGrounded && verticalVelocity <= 0f)
            {
                verticalVelocity = -Mathf.Max(groundStickSpeed, horizontalVelocity.magnitude);
                isStuckToGround = true;
                return;
            }
            if (isStuckToGround)
            {
                isStuckToGround = false;
                verticalVelocity = Mathf.Max(verticalVelocity, -groundStickSpeed);
            }

            float currentGravity = gravity;
            bool jumpHeld = jumpAction != null && jumpAction.action.IsPressed();
            if (isJumping && verticalVelocity > 0f && !jumpHeld) currentGravity *= releasedJumpGravityMultiplier;

            verticalVelocity = Mathf.Max(verticalVelocity - currentGravity * Time.deltaTime, -maxFallSpeed);
        }
    }
}
