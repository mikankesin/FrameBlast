using System.Collections;
using FrameBlast.Combat;
using UnityEngine;

namespace FrameBlast.Player
{
    /// <summary>穴に落ちたときの流れ。画面が暗くなる → 落ちる前の足場に戻って少し体力が減る → 明るくなる。これだけでは倒れない</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PlayerMovement), typeof(PlayerAim), typeof(Health))]
    public class PlayerFall : MonoBehaviour, IScreenDarkness
    {
        [Tooltip("減る体力。残りが少ないときは 1 だけ残す")]
        [SerializeField, Min(0f)] float damage = 10f;
        [Tooltip("暗くなる・明るくなるのにかかる時間（秒）")]
        [SerializeField, Min(0.01f)] float fadeTime = 0.3f;
        [Tooltip("戻ってから、明るくなり始めるまでの時間（秒）。カメラが落ち着くのを待つ")]
        [SerializeField, Min(0f)] float darkTime = 0.25f;

        PlayerMovement movement;
        PlayerAim aim;
        Health health;

        /// <summary>落ちてから、また動けるようになるまでの間か</summary>
        public bool IsFalling { get; private set; }

        /// <summary>画面の暗さ（0〜1）</summary>
        public float Darkness { get; private set; }

        void Awake()
        {
            movement = GetComponent<PlayerMovement>();
            aim = GetComponent<PlayerAim>();
            health = GetComponent<Health>();
        }

        void OnDisable()
        {
            if (IsFalling) movement.enabled = true;
            IsFalling = false;
            Darkness = 0f;
        }

        /// <summary>落ちたので、point の場所と向きに戻す</summary>
        public void ReturnTo(Transform point)
        {
            if (IsFalling || health.IsDead || !isActiveAndEnabled) return;
            StartCoroutine(Run(point));
        }

        IEnumerator Run(Transform point)
        {
            IsFalling = true;
            yield return Fade(1f);

            movement.enabled = false;
            float yaw = point.eulerAngles.y;
            movement.Teleport(point.position, yaw);
            aim.SnapThirdPerson(yaw);
            health.TakeDamage(Mathf.Min(damage, health.Current - 1f));
            yield return new WaitForSeconds(darkTime);

            movement.enabled = true;
            IsFalling = false;
            yield return Fade(0f);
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
