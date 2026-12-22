using System;
using FrameBlast.Enemies;
using FrameBlast.Items;
using FrameBlast.Photography;
using FrameBlast.Player;
using FrameBlast.Skills;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FrameBlast.Capturing
{
    /// <summary>
    /// 使い捨てカメラ。構えている間に持ち替え、弱らせたモンスターを撮ると捕まえられる。
    /// ・捕まえられるかは運ではなく、相手の体力と状態で決まる（EnemyBrain.CanBeCaptured）
    /// ・撮ると、捕まえられなくても 1 つ減る。モンスターが写っていなければ、シャッターは切れない
    /// ・構えをやめるか、使い切ると、ふつうのカメラに戻る
    /// 捕まえた写真をどうするか（スキルにするか）は、Captured を受け取った側が決める。
    /// </summary>
    [RequireComponent(typeof(PhotoCamera), typeof(PlayerAim), typeof(PlayerInventory))]
    [RequireComponent(typeof(PlayerSkills))]
    public class CaptureCamera : MonoBehaviour, IShotReceiver
    {
        /// <summary>写っている相手を調べ直す間隔（秒）</summary>
        const float CheckInterval = 0.1f;

        /// <summary>捕まえる相手になるか。宝箱のふりをしているミミックは、正体が分からないように除く</summary>
        static readonly Predicate<PhotoSubject> isEnemy =
            subject => subject.TryGetComponent(out EnemyBrain enemy) && enemy.State != EnemyState.Disguise;

        [Tooltip("InputSystem_Actions の Player/SwitchCamera")]
        [SerializeField] InputActionReference switchAction;
        [Tooltip("使うアイテム")]
        [SerializeField] CaptureCameraData item;

        PhotoCamera photoCamera;
        PlayerAim aim;
        PlayerInventory inventory;
        PlayerSkills skills;
        SubjectFraming framing;
        float nextCheckTime;

        /// <summary>持ち替えたとき（使い捨てカメラにしたなら true）</summary>
        public event Action<bool> Switched;
        /// <summary>できないことをしようとしたとき（持っていない・モンスターが写っていない）</summary>
        public event Action Refused;
        /// <summary>捕まえたとき。写真は、受け取った側が持ち主になる</summary>
        public event Action<Photo> Captured;
        /// <summary>撮ったが、捕まえられなかったとき</summary>
        public event Action Escaped;

        /// <summary>使い捨てカメラに持ち替えているか</summary>
        public bool IsActive { get; private set; }
        /// <summary>狙っている相手。写っていなければ null</summary>
        public EnemyBrain Target { get; private set; }
        /// <summary>狙っている相手の名前</summary>
        public string TargetName => Target != null ? framing.Subject.Data.DisplayName : "";
        public CaptureState State { get; private set; }
        public CaptureCameraData Item => item;
        /// <summary>残りの数</summary>
        public int Count => inventory.CountOf(item);
        /// <summary>画面に出す、持ち替えるボタンの名前</summary>
        public string ButtonName => switchAction.action.GetBindingDisplayString(0);

        void Awake()
        {
            photoCamera = GetComponent<PhotoCamera>();
            aim = GetComponent<PlayerAim>();
            inventory = GetComponent<PlayerInventory>();
            skills = GetComponent<PlayerSkills>();
        }

        void OnEnable()
        {
            switchAction.action.Enable();
        }

        void Update()
        {
            if (!aim.IsAiming)
            {
                IsActive = false;
                return;
            }
            if (switchAction.action.WasPressedThisFrame()) Switch();
            if (IsActive && Time.time >= nextCheckTime) FindTarget();
        }

        void Switch()
        {
            if (!IsActive && Count == 0)
            {
                Refused?.Invoke();
                return;
            }
            IsActive = !IsActive;
            if (IsActive) FindTarget();
            Switched?.Invoke(IsActive);
        }

        void FindTarget()
        {
            nextCheckTime = Time.time + CheckInterval;
            Target = photoCamera.TryFindMain(isEnemy, out framing) ? framing.Subject.GetComponent<EnemyBrain>() : null;
            if (Target == null) State = CaptureState.NoTarget;
            else if (skills.Recipes.SkillFrom(framing.Subject.Data) == null) State = CaptureState.CannotCapture;
            else State = Target.CanBeCaptured ? CaptureState.Ready : CaptureState.TooHealthy;
        }

        public bool TryShoot()
        {
            FindTarget();
            if (State == CaptureState.NoTarget || !inventory.TryTake(item, 1))
            {
                Refused?.Invoke();
                return false;
            }

            if (State == CaptureState.Ready)
            {
                Photo photo = photoCamera.Take(framing);
                Target.Capture();
                Captured?.Invoke(photo);
            }
            else
            {
                Escaped?.Invoke();
            }
            if (Count == 0) IsActive = false;
            else FindTarget();
            return true;
        }
    }
}
