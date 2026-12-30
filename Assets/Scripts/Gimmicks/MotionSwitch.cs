using FrameBlast.Abilities;
using FrameBlast.Combat;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Gimmicks
{
    /// <summary>
    /// 【4. 動きを移す】動きの写った写真を当てると入るスイッチ。止まっていた仕掛けが、写真と同じ動きを始める。
    /// 必要な能力があれば、そのモードで撮った写真でないと入らない。
    /// 例：回っている水車を撮って、止まった歯車に撃つと、歯車が回り出して橋が上がる。
    /// </summary>
    [RequireComponent(typeof(GimmickTarget))]
    public class MotionSwitch : GimmickSwitch
    {
        [Header("動きを移す")]
        [Tooltip("必要な能力。空なら、いつでも移せる")]
        [SerializeField] CameraAbilityData requiredAbility;
        [Tooltip("必要な動き")]
        [SerializeField] PhotoMotion needed = PhotoMotion.Spin;
        [Tooltip("入っている間、動かすもの")]
        [SerializeField] GimmickMotion[] motions = new GimmickMotion[0];

        GimmickTarget target;

        void Awake()
        {
            target = GetComponent<GimmickTarget>();
        }

        void OnEnable() => target.PhotoReceived += OnPhotoReceived;

        void OnDisable() => target.PhotoReceived -= OnPhotoReceived;

        void OnPhotoReceived(Photo photo, Hit hit)
        {
            if (Accepts(photo)) TurnOn();
            else if (!IsOn) Refuse();
        }

        protected override bool Accepts(Photo photo)
        {
            return photo.Motion == needed && needed != PhotoMotion.None && photo.Carries(requiredAbility);
        }

        protected override void OnSwitched()
        {
            target.IsClosed = IsOn && StaysOn;
            foreach (GimmickMotion motion in motions) motion.IsPowered = IsOn;
        }
    }
}
