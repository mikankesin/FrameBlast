using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Gimmicks
{
    /// <summary>
    /// 【6. 同じ構図】見本の写真と同じ場所・同じ向きで撮ると入るスイッチ。
    /// 目印（marks）が、見本と同じところに写っているかで比べる。近くの目印と遠くの目印を混ぜておくと、立つ場所まで合わせないと入らない。
    /// 画面の横幅や、レンズの広さが違っても、同じように比べられる。
    /// </summary>
    public class SameFrameSwitch : GimmickSwitch
    {
        [Header("同じ構図")]
        [Tooltip("見本の写真を撮った場所と向き")]
        [SerializeField] Transform viewpoint;
        [Tooltip("比べる目印。手前と奥に、合わせて 3 つ以上置く")]
        [SerializeField] Transform[] marks = new Transform[0];
        [Tooltip("見本とのずれを、どこまで許すか（正面の 1 m 先で何 m ずれるか。0.1 で約 6 度）")]
        [SerializeField, Range(0.01f, 0.5f)] float tolerance = 0.1f;
        [Tooltip("見本の場所から、これより離れると入らない（m）")]
        [SerializeField, Min(0.1f)] float maxDistance = 2f;

        [Header("近づいたとき")]
        [Tooltip("構えている間、構図が合ってくると光るところ")]
        [SerializeField] GimmickGlow hint;

        public Transform Viewpoint => viewpoint;

        void OnEnable() => PhotoCamera.ShutterOpened += OnShutterOpened;

        void OnDisable() => PhotoCamera.ShutterOpened -= OnShutterOpened;

        void OnShutterOpened(PhotoCamera photoCamera)
        {
            if (!IsOn && TryMeasure(photoCamera.ViewCamera.transform, out float error) && error <= tolerance) TurnOn();
        }

        protected override void Update()
        {
            base.Update();
            if (hint == null || IsOn) return;
            PhotoCamera photoCamera = PhotoCamera.Current;
            float closeness = 0f;
            if (photoCamera != null && photoCamera.IsReady && TryMeasure(photoCamera.ViewCamera.transform, out float error))
                closeness = Mathf.InverseLerp(tolerance * 4f, tolerance, error);
            // 合うまでは、弱い光にとどめる
            hint.SetLevel(closeness >= 1f ? 1f : closeness * 0.5f);
        }

        /// <summary>見本とのずれを測る。離れすぎているか、目印が後ろにあれば false</summary>
        public bool TryMeasure(Transform view, out float error)
        {
            error = float.PositiveInfinity;
            if (marks.Length == 0 || Vector3.Distance(view.position, viewpoint.position) > maxDistance) return false;

            float sum = 0f;
            foreach (Transform mark in marks)
            {
                if (!TryProject(view, mark.position, out Vector2 now) || !TryProject(viewpoint, mark.position, out Vector2 wanted)) return false;
                sum += Vector2.Distance(now, wanted);
            }
            error = sum / marks.Length;
            return true;
        }

        /// <summary>view から見た point の位置。1 m 先に置いた板のどこに映るかで表す（視野の広さによらない）</summary>
        static bool TryProject(Transform view, Vector3 point, out Vector2 position)
        {
            Vector3 local = Quaternion.Inverse(view.rotation) * (point - view.position);
            position = local.z > 0.01f ? new Vector2(local.x, local.y) / local.z : default;
            return local.z > 0.01f;
        }

        void OnDrawGizmosSelected()
        {
            if (viewpoint == null) return;
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(viewpoint.position, 0.15f);
            Gizmos.DrawRay(viewpoint.position, viewpoint.forward);
            foreach (Transform mark in marks) if (mark != null) Gizmos.DrawLine(viewpoint.position, mark.position);
        }
    }
}
