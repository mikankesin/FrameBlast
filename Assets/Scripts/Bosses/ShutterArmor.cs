using FrameBlast.Abilities;
using FrameBlast.Combat;
using UnityEngine;

namespace FrameBlast.Bosses
{
    /// <summary>
    /// 【刻みの番人】背中の核のほかに、胸のシャッターの奥も弱点。
    /// シャッターは攻撃のときに少しだけ開くので、開いた瞬間を撮って止めると、正面からも狙える。
    /// 後半は、まわりを回る石の板（SlabRing）にさえぎられると届かない。
    /// </summary>
    [RequireComponent(typeof(EnemyPhotoStop))]
    public class ShutterArmor : BackArmor
    {
        [Header("胸のシャッター")]
        [Tooltip("シャッターの羽根のうちの 1 枚（骨）")]
        [SerializeField] Transform blade;
        [Tooltip("羽根がこの角度より回っていたら、開いているとみなす（度）")]
        [SerializeField, Range(1f, 90f)] float openAngle = 24f;
        [Tooltip("正面から、この角度までに当たれば、開いた胸に届く（度）")]
        [SerializeField, Range(0f, 90f)] float frontAngle = 55f;

        EnemyPhotoStop stop;
        SlabRing slabs;
        Quaternion closed;

        /// <summary>胸のシャッターが開いているか</summary>
        public bool IsShutterOpen => Quaternion.Angle(blade.localRotation, closed) >= openAngle;

        protected override void Awake()
        {
            base.Awake();
            stop = GetComponent<EnemyPhotoStop>();
            slabs = GetComponent<SlabRing>();
            closed = blade.localRotation;
        }

        protected override bool IsWeakTo(in Hit hit)
        {
            if (slabs != null && slabs.isActiveAndEnabled && slabs.Covers(hit.Direction)) return false;
            if (base.IsWeakTo(hit)) return true;
            if (!stop.IsActive || !IsShutterOpen) return false;
            Vector3 from = new Vector3(-hit.Direction.x, 0f, -hit.Direction.z);
            return from.sqrMagnitude > 0.0001f && Vector3.Angle(from, transform.forward) <= frontAngle;
        }
    }
}
