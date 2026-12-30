using FrameBlast.Combat;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Gimmicks
{
    /// <summary>
    /// 【3. 裏の的】決まった側から当てると入るスイッチ。
    /// モンスターの写真は、撮った方向から回り込んで当たる。後ろから撮った写真なら、手前からは届かない裏側に当てられる。
    /// 正面は GimmickTarget の向き（Z の正の側）。
    /// </summary>
    [RequireComponent(typeof(GimmickTarget))]
    public class SideSwitch : GimmickSwitch
    {
        [Header("裏の的")]
        [Tooltip("どちら側から当てると入るか")]
        [SerializeField] ShotDirection side = ShotDirection.Back;
        [Tooltip("その側から、左右に何度ずれてもよいか")]
        [SerializeField, Range(5f, 90f)] float tolerance = 70f;

        GimmickTarget target;

        void Awake()
        {
            target = GetComponent<GimmickTarget>();
        }

        void OnEnable() => target.Struck += OnStruck;

        void OnDisable() => target.Struck -= OnStruck;

        void OnStruck(Hit hit)
        {
            if (IsFromSide(hit.Direction)) TurnOn();
            else if (!IsOn) Refuse();
        }

        // 撮った方向から回り込んで当たるのは、モンスターの写真だけ
        protected override bool Accepts(Photo photo) => photo.Kind == SubjectKind.Monster && photo.Direction == side;

        protected override void OnSwitched() => target.IsClosed = IsOn && StaysOn;

        /// <summary>direction の向きに飛んできたものが、決まった側から来たか</summary>
        bool IsFromSide(Vector3 direction)
        {
            Vector3 from = transform.InverseTransformDirection(-direction);
            from.y = 0f;
            return from.sqrMagnitude > 0.0001f && Vector3.Angle(from, SideVector()) <= tolerance;
        }

        Vector3 SideVector()
        {
            switch (side)
            {
                case ShotDirection.Back: return Vector3.back;
                case ShotDirection.Left: return Vector3.left;
                case ShotDirection.Right: return Vector3.right;
                default: return Vector3.forward;
            }
        }
    }
}
