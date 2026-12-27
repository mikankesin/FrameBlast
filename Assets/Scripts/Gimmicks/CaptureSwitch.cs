using UnityEngine;
using FrameBlast.Capturing;
using FrameBlast.Photography;
using FrameBlast.Player;

namespace FrameBlast.Gimmicks
{
    /// <summary>使い捨てカメラでモンスターを捕まえると入るスイッチ。どのモンスターでもよい</summary>
    public class CaptureSwitch : GimmickSwitch
    {
        [Header("捕まえると入る")]
        [Tooltip("プレイヤーがこの距離より近いときに捕まえた分だけ数える（m）")]
        [SerializeField, Min(1f)] float range = 20f;

        CaptureCamera captureCamera;

        void OnDisable()
        {
            if (captureCamera != null) captureCamera.Captured -= OnCaptured;
            captureCamera = null;
        }

        protected override void Update()
        {
            base.Update();
            if (captureCamera != null || PlayerHitReceiver.Current == null) return;
            captureCamera = PlayerHitReceiver.Current.GetComponent<CaptureCamera>();
            captureCamera.Captured += OnCaptured;
        }

        void OnCaptured(Photo photo)
        {
            if (Vector3.Distance(captureCamera.transform.position, transform.position) <= range) TurnOn();
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, range);
        }
    }
}
