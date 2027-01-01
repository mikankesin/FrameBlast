using FrameBlast.Settings;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FrameBlast.Photography
{
    /// <summary>
    /// フォトモードのカメラ。プレイヤーのまわりを自由に動き、ズームと傾きを変えられる。
    /// 使っている間は Cinemachine を止めて、いつもの画面のカメラを直接動かす。時間が止まっていても動く。
    /// </summary>
    public class FreePhotoCamera : MonoBehaviour
    {
        const int SlideSteps = 3;
        const float Skin = 0.02f;
        const float PitchLimit = 88f;

        [Header("入力（InputSystem_Actions の FreePhoto）")]
        [SerializeField] InputActionReference moveAction;
        [SerializeField] InputActionReference lookAction;
        [SerializeField] InputActionReference riseAction;
        [SerializeField] InputActionReference zoomAction;
        [SerializeField] InputActionReference rollAction;
        [SerializeField] InputActionReference resetAction;

        [Header("参照")]
        [SerializeField] Camera view;
        [SerializeField] CinemachineBrain brain;
        [Tooltip("動ける範囲の真ん中（プレイヤーの頭のあたり）")]
        [SerializeField] Transform center;

        [Header("動き")]
        [Tooltip("動く速さ（m/秒）")]
        [SerializeField, Min(0.1f)] float moveSpeed = 3.5f;
        [Tooltip("真ん中から離れられる距離（m）")]
        [SerializeField, Min(1f)] float range = 12f;
        [Tooltip("壁や地面から離しておく距離（m）")]
        [SerializeField, Min(0.01f)] float radius = 0.2f;
        [SerializeField] LayerMask obstacles = Physics.DefaultRaycastLayers;
        [Tooltip("速さの変わり方のなめらかさ（秒）")]
        [SerializeField, Min(0.01f)] float smoothTime = 0.12f;

        [Header("向き")]
        [Tooltip("マウスを 1 ピクセル動かしたときに回る角度（度）")]
        [SerializeField, Min(0.01f)] float mouseSpeed = 0.1f;
        [Tooltip("スティックをいっぱいに倒したときに回る速さ（度/秒）")]
        [SerializeField, Min(1f)] float stickSpeed = 110f;
        [Tooltip("傾ける速さ（度/秒）")]
        [SerializeField, Min(1f)] float rollSpeed = 40f;
        [SerializeField, Range(0f, 180f)] float maxRoll = 90f;

        [Header("ズーム")]
        [Tooltip("いちばん寄ったときと、いちばん引いたときの視野（度）")]
        [SerializeField] Vector2 fieldOfView = new Vector2(12f, 80f);
        [Tooltip("ホイール 1 目盛りで変わる割合")]
        [SerializeField, Range(0.01f, 0.5f)] float wheelZoom = 0.08f;
        [Tooltip("ボタンを押し続けたときに、1 秒で変わる割合")]
        [SerializeField, Range(0.1f, 0.9f)] float holdZoom = 0.55f;

        [Header("始まり")]
        [Tooltip("始めるときに、真ん中からこれより近ければ、後ろに下がる（構えている途中など。m）")]
        [SerializeField, Min(0f)] float minStartDistance = 1.2f;
        [SerializeField, Min(0f)] float startDistance = 2.6f;

        Vector3 position, startPosition, velocity, acceleration;
        float yaw, pitch, roll, startYaw, startPitch;
        float zoom, zoomTarget, zoomVelocity, startZoom;

        /// <summary>今見えているところから、カメラを動かし始める</summary>
        public void Begin()
        {
            brain.enabled = false;
            Vector3 angles = view.transform.eulerAngles;
            startYaw = angles.y;
            startPitch = Mathf.DeltaAngle(0f, angles.x);
            startZoom = Mathf.Clamp(view.fieldOfView, fieldOfView.x, fieldOfView.y);
            startPosition = view.transform.position;
            if (Vector3.Distance(startPosition, center.position) < minStartDistance)
                startPosition = Slide(center.position, Quaternion.Euler(startPitch, startYaw, 0f) * Vector3.back * startDistance);
            ResetPose();
            lookAction.action.actionMap.Enable();
            Apply();
        }

        /// <summary>いつものカメラに戻す</summary>
        public void End()
        {
            lookAction.action.actionMap.Disable();
            brain.enabled = true;
        }

        /// <summary>フォトモードの間、毎フレーム呼ぶ</summary>
        public void Tick(float deltaTime)
        {
            if (resetAction.action.WasPressedThisFrame()) ResetPose();
            Turn(deltaTime);
            Zoom(deltaTime);
            Move(deltaTime);
            Apply();
        }

        void ResetPose()
        {
            position = startPosition;
            yaw = startYaw;
            pitch = startPitch;
            roll = 0f;
            zoom = zoomTarget = startZoom;
            velocity = acceleration = Vector3.zero;
            zoomVelocity = 0f;
        }

        void Turn(float deltaTime)
        {
            SettingsData settings = GameSettings.Current;
            Vector2 look = lookAction.action.ReadValue<Vector2>() * (IsMouse(lookAction.action) ? mouseSpeed : stickSpeed * deltaTime);
            // 寄っているときほど、ゆっくり回す
            look *= settings.lookSpeed * (zoom / startZoom);
            yaw += look.x;
            pitch = Mathf.Clamp(pitch + (settings.invertY ? look.y : -look.y), -PitchLimit, PitchLimit);
            roll = Mathf.Clamp(roll + rollAction.action.ReadValue<float>() * rollSpeed * deltaTime, -maxRoll, maxRoll);
        }

        void Zoom(float deltaTime)
        {
            float amount = zoomAction.action.ReadValue<float>();
            if (!Mathf.Approximately(amount, 0f))
            {
                zoomTarget *= IsMouse(zoomAction.action) ? Mathf.Pow(1f - wheelZoom, Mathf.Sign(amount)) : Mathf.Pow(1f - holdZoom, amount * deltaTime);
                zoomTarget = Mathf.Clamp(zoomTarget, fieldOfView.x, fieldOfView.y);
            }
            zoom = Mathf.SmoothDamp(zoom, zoomTarget, ref zoomVelocity, smoothTime, Mathf.Infinity, deltaTime);
        }

        void Move(float deltaTime)
        {
            Vector2 input = Vector2.ClampMagnitude(moveAction.action.ReadValue<Vector2>(), 1f);
            Vector3 wanted = Quaternion.Euler(pitch, yaw, 0f) * new Vector3(input.x, 0f, input.y) + Vector3.up * riseAction.action.ReadValue<float>();
            velocity = Vector3.SmoothDamp(velocity, Vector3.ClampMagnitude(wanted, 1f) * moveSpeed, ref acceleration, smoothTime, Mathf.Infinity, deltaTime);
            Vector3 target = center.position + Vector3.ClampMagnitude(position + velocity * deltaTime - center.position, range);
            position = Slide(position, target - position);
        }

        /// <summary>from から move だけ動かす。壁や地面に当たったら、通り抜けずに、沿ってすべる</summary>
        Vector3 Slide(Vector3 from, Vector3 move)
        {
            for (int i = 0; i < SlideSteps && move.sqrMagnitude > 0.000001f; i++)
            {
                float distance = move.magnitude;
                Vector3 direction = move / distance;
                if (!Physics.SphereCast(from, radius, direction, out RaycastHit hit, distance + Skin, obstacles, QueryTriggerInteraction.Ignore)) return from + move;
                float travel = Mathf.Max(0f, hit.distance - Skin);
                from += direction * travel;
                move = Vector3.ProjectOnPlane(move - direction * travel, hit.normal);
            }
            return from;
        }

        void Apply()
        {
            view.transform.SetPositionAndRotation(position, Quaternion.Euler(pitch, yaw, roll));
            view.fieldOfView = zoom;
        }

        static bool IsMouse(InputAction action) => action.activeControl != null && action.activeControl.device is Mouse;
    }
}
