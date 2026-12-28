using System.Collections;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Travel
{
    /// <summary>目印への移動。画面が暗くなる → 目印の前に立つ → 明るくなる。暗い間は動けず、攻撃も受けない</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PlayerMovement), typeof(PlayerAim), typeof(PlayerHitReceiver))]
    public class PlayerTravel : MonoBehaviour, IScreenDarkness
    {
        [Tooltip("暗くなる・明るくなるのにかかる時間（秒）")]
        [SerializeField, Min(0.01f)] float fadeTime = 0.35f;
        [Tooltip("着いてから、明るくなり始めるまでの時間（秒）。まわりの木や草が出そろうのを待つ")]
        [SerializeField, Min(0f)] float darkTime = 0.6f;

        PlayerMovement movement;
        PlayerAim aim;
        PlayerHitReceiver hits;

        public bool IsTravelling { get; private set; }

        /// <summary>画面の暗さ（0〜1）</summary>
        public float Darkness { get; private set; }

        void Awake()
        {
            movement = GetComponent<PlayerMovement>();
            aim = GetComponent<PlayerAim>();
            hits = GetComponent<PlayerHitReceiver>();
        }

        void OnDisable()
        {
            if (IsTravelling) Finish();
            Darkness = 0f;
        }

        public void GoTo(TravelPoint point)
        {
            if (IsTravelling || PlayerDefeat.InProgress || !isActiveAndEnabled) return;
            StartCoroutine(Run(point.ArrivalPosition, point.ArrivalYaw));
        }

        IEnumerator Run(Vector3 position, float yaw)
        {
            IsTravelling = true;
            movement.enabled = false;
            hits.enabled = false;
            yield return Fade(1f);

            movement.Teleport(position, yaw);
            aim.SnapThirdPerson(yaw);
            yield return new WaitForSeconds(darkTime);

            Finish();
            yield return Fade(0f);
        }

        void Finish()
        {
            movement.enabled = true;
            hits.enabled = true;
            IsTravelling = false;
        }

        IEnumerator Fade(float target)
        {
            while (Darkness != target)
            {
                Darkness = Mathf.MoveTowards(Darkness, target, Time.deltaTime / fadeTime);
                yield return null;
            }
        }
    }
}
