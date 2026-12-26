using System.Collections.Generic;
using UnityEngine;

namespace FrameBlast.Gimmicks
{
    /// <summary>
    /// 動く床。上に立っている人（CharacterController）を、床と一緒に運ぶ。
    /// 床の GimmickMotion が動いたあと、人が歩く前に動かす。
    /// </summary>
    [DefaultExecutionOrder(-40)]
    [RequireComponent(typeof(BoxCollider))]
    public class PlatformCarrier : MonoBehaviour
    {
        /// <summary>床の上のどこまでを、乗っているとみなすか（m）</summary>
        const float ReachHeight = 0.25f;
        /// <summary>運ぶときに、床へ軽く押し付ける量（m）。立っている判定が切れないようにする</summary>
        const float PressDown = 0.03f;

        [Tooltip("これより速く動いている間は、乗っている人を運ばない（m/秒）。足の下から抜けて、乗っていられない")]
        [SerializeField, Min(0f)] float maxCarrySpeed = 100f;

        static readonly Collider[] overlaps = new Collider[16];

        readonly HashSet<CharacterController> riders = new HashSet<CharacterController>();
        BoxCollider floor;
        Vector3 lastPosition;

        void Awake()
        {
            floor = GetComponent<BoxCollider>();
        }

        void OnEnable()
        {
            lastPosition = transform.position;
        }

        void Update()
        {
            Vector3 delta = transform.position - lastPosition;
            if (delta.sqrMagnitude < 1e-10f) return;

            if (delta.magnitude <= maxCarrySpeed * Time.deltaTime)
            {
                FindRiders();
                foreach (CharacterController rider in riders) rider.Move(delta + Vector3.down * PressDown);
            }
            lastPosition = transform.position;
            // 床の当たり判定も、人が歩く前に今の場所へ移す
            Physics.SyncTransforms();
        }

        /// <summary>動く前の床の上に立っている人を探す</summary>
        void FindRiders()
        {
            riders.Clear();
            Vector3 scale = transform.lossyScale;
            Vector3 half = Vector3.Scale(floor.size * 0.5f, scale);
            Vector3 center = lastPosition + transform.rotation * Vector3.Scale(floor.center, scale);
            center += Vector3.up * (half.y + ReachHeight * 0.5f);
            half.y = ReachHeight * 0.5f;
            int count = Physics.OverlapBoxNonAlloc(center, half, overlaps, transform.rotation, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                if (overlaps[i] is CharacterController controller && controller.enabled) riders.Add(controller);
            }
        }
    }
}
