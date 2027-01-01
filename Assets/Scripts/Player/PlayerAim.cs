using FrameBlast.Equipment;
using FrameBlast.Settings;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

namespace FrameBlast.Player
{
    /// <summary>
    /// カメラを構える（エイム）。
    /// ・Aim を押している間、一人称カメラ（ファインダー視点）に切り替える。設定で、押すたびに切り替わるようにもできる
    /// ・構えている間はモデルを隠して、影だけ残す
    /// ・構えをやめたら、三人称カメラを一人称で見ていた向きに合わせてから戻す
    /// カメラの切り替えそのもの（なめらかにつなぐ）は CinemachineBrain に任せる。
    /// </summary>
    [RequireComponent(typeof(PlayerMovement))]
    public class PlayerAim : MonoBehaviour
    {
        [Header("入力")]
        [Tooltip("InputSystem_Actions の Player/Aim")]
        [SerializeField] InputActionReference aimAction;

        [Header("カメラ")]
        [Tooltip("構えたときの一人称カメラ（Pan Tilt 付き）")]
        [SerializeField] CinemachineCamera aimCamera;
        [Tooltip("ふだんの三人称カメラの Orbital Follow。構えをやめたとき、向きをそろえるのに使う")]
        [SerializeField] CinemachineOrbitalFollow thirdPersonOrbit;
        [Tooltip("構えている間の一人称カメラの Priority。三人称カメラより大きくする")]
        [SerializeField] int aimingPriority = 20;
        [Tooltip("構えていない間の一人称カメラの Priority。三人称カメラより小さくする")]
        [SerializeField] int idlePriority = -1;

        [Header("モデル")]
        [Tooltip("構えている間に隠すモデル。この下のすべての Renderer を影だけにする")]
        [SerializeField] Transform modelRoot;
        [Tooltip("構えてからモデルを隠すまでの時間（秒）。カメラが顔に近づくころに隠すと自然に見える")]
        [SerializeField, Min(0f)] float hideModelDelay = 0.1f;

        PlayerMovement movement;
        PlayerStats stats;
        float baseFieldOfView;
        float fieldOfViewOffset;
        CinemachinePanTilt aimPanTilt;
        Renderer[] modelRenderers;
        ShadowCastingMode[] originalShadowModes;
        bool isAiming;
        bool modelHidden;
        float aimStartTime;

        /// <summary>構えているか</summary>
        public bool IsAiming => isAiming;

        /// <summary>プレイヤーの見た目のモデル。ムービーが隠すときにも使う</summary>
        public Transform ModelRoot => modelRoot;

        /// <summary>構えたときの視野に足す角度（度）。シャッターの演出で使う</summary>
        public float FieldOfViewOffset
        {
            get => fieldOfViewOffset;
            set
            {
                fieldOfViewOffset = value;
                ApplyFieldOfView();
            }
        }

        void Awake()
        {
            movement = GetComponent<PlayerMovement>();
            stats = GetComponent<PlayerStats>();
            if (aimCamera != null)
            {
                aimPanTilt = aimCamera.GetComponent<CinemachinePanTilt>();
                baseFieldOfView = aimCamera.Lens.FieldOfView;
            }

            modelRenderers = modelRoot != null ? modelRoot.GetComponentsInChildren<Renderer>(true) : new Renderer[0];
            originalShadowModes = new ShadowCastingMode[modelRenderers.Length];
            for (int i = 0; i < modelRenderers.Length; i++) originalShadowModes[i] = modelRenderers[i].shadowCastingMode;
        }

        void OnEnable()
        {
            if (aimAction != null) aimAction.action.Enable();
            if (aimCamera != null) aimCamera.Priority = idlePriority;
            if (stats != null) stats.Changed += ApplyFieldOfView;
            ApplyFieldOfView();
        }

        void OnDisable()
        {
            if (isAiming) SetAiming(false);
            if (stats != null) stats.Changed -= ApplyFieldOfView;
        }

        /// <summary>構えたときの視野を、装備（レンズ）に合わせる</summary>
        void ApplyFieldOfView()
        {
            if (aimCamera == null || stats == null) return;
            aimCamera.Lens.FieldOfView = baseFieldOfView * stats.Current.Multiplier(PlayerStat.FieldOfView) + fieldOfViewOffset;
        }

        void Update()
        {
            bool wantsToAim = aimAction != null && WantsToAim(aimAction.action);
            if (wantsToAim != isAiming) SetAiming(wantsToAim);

            if (isAiming && !modelHidden && Time.time - aimStartTime >= hideModelDelay) SetModelHidden(true);
        }

        /// <summary>
        /// 今構えたいか。押すたびに切り替える設定のときは、回避・ダッシュでやめる。
        /// 会話・メニュー・倒れたときは、操作そのものが止められるので、それでやめる。
        /// </summary>
        bool WantsToAim(InputAction action)
        {
            if (!GameSettings.Current.toggleAim) return action.IsPressed();
            if (!action.enabled || movement.IsDodging || movement.DashPressed) return false;
            return action.WasPressedThisFrame() ? !isAiming : isAiming;
        }

        void SetAiming(bool aiming)
        {
            isAiming = aiming;
            movement.SetAimMode(aiming);
            if (aimCamera != null) aimCamera.Priority = aiming ? aimingPriority : idlePriority;

            if (aiming)
            {
                aimStartTime = Time.time;
            }
            else
            {
                SetModelHidden(false);
                MatchThirdPersonToAim();
            }
        }

        /// <summary>
        /// 三人称カメラの回る位置を、一人称カメラで見ていた向きに合わせる。
        /// 左右（Pan）はそのまま、上下（Tilt）は三人称カメラの動ける範囲に収める。
        /// </summary>
        void MatchThirdPersonToAim()
        {
            if (thirdPersonOrbit == null || aimPanTilt == null) return;
            thirdPersonOrbit.HorizontalAxis.Value = thirdPersonOrbit.HorizontalAxis.ClampValue(aimPanTilt.PanAxis.Value);
            thirdPersonOrbit.VerticalAxis.Value = thirdPersonOrbit.VerticalAxis.ClampValue(aimPanTilt.TiltAxis.Value);
        }

        /// <summary>三人称カメラを、yaw の向きを見る位置（後ろ側）に回す</summary>
        public void SetThirdPersonYaw(float yaw)
        {
            if (thirdPersonOrbit != null) thirdPersonOrbit.HorizontalAxis.Value = thirdPersonOrbit.HorizontalAxis.ClampValue(Mathf.DeltaAngle(0f, yaw));
        }

        /// <summary>三人称カメラを、yaw の向きを見る位置へすぐに移す（遠くへ移したとき）。前の場所からカメラが飛んでこないようにする</summary>
        public void SnapThirdPerson(float yaw)
        {
            if (thirdPersonOrbit == null) return;
            SetThirdPersonYaw(yaw);
            thirdPersonOrbit.VerticalAxis.Value = thirdPersonOrbit.VerticalAxis.Center;
            thirdPersonOrbit.VirtualCamera.PreviousStateIsValid = false;
        }

        /// <summary>モデルを隠す（影だけにする）／元に戻す</summary>
        void SetModelHidden(bool hidden)
        {
            modelHidden = hidden;
            for (int i = 0; i < modelRenderers.Length; i++)
            {
                if (modelRenderers[i] == null) continue;
                modelRenderers[i].shadowCastingMode = hidden ? ShadowCastingMode.ShadowsOnly : originalShadowModes[i];
            }
        }
    }
}
