using System;
using FrameBlast.Abilities;
using FrameBlast.Audio;
using FrameBlast.Effects;
using FrameBlast.Photography;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Bosses
{
    /// <summary>
    /// 【霧鏡のフクロウ】姿を消したときに混じる、まぼろし。「見通す」モードのファインダーにだけ写り、撮ると消える。
    /// 本物はいつもこちらを見ているが、まぼろしは目をそらしている。
    /// </summary>
    [RequireComponent(typeof(PhotoSubject), typeof(GhostView))]
    public class EyeDecoy : MonoBehaviour
    {
        [SerializeField] Animator animator;
        [SerializeField] string animationState = "Locomotion";
        [Tooltip("相手から目をそらす角度の範囲（度）")]
        [SerializeField] Vector2 lookAway = new Vector2(110f, 180f);
        [SerializeField, Min(0f)] float turnSpeed = 90f;
        [SerializeField] OneShotEffect popEffect;
        [SerializeField] SoundData popSound;

        PhotoSubject subject;
        GhostView ghost;
        float awayAngle;

        /// <summary>撮られて消えたとき</summary>
        public event Action<EyeDecoy> Popped;

        void Awake()
        {
            subject = GetComponent<PhotoSubject>();
            ghost = GetComponent<GhostView>();
            ghost.IsHidden = true;
            awayAngle = UnityEngine.Random.Range(lookAway.x, lookAway.y) * (UnityEngine.Random.value < 0.5f ? -1f : 1f);
            transform.rotation = AwayRotation();
        }

        void OnEnable() => subject.Exposed += OnExposed;

        void OnDisable() => subject.Exposed -= OnExposed;

        void Start() => animator.Play(animationState, 0, UnityEngine.Random.value);

        void Update() => transform.rotation = Quaternion.RotateTowards(transform.rotation, AwayRotation(), turnSpeed * Time.deltaTime);

        Quaternion AwayRotation()
        {
            PlayerHitReceiver player = PlayerHitReceiver.Current;
            if (player == null) return transform.rotation;
            Vector3 to = player.transform.position - transform.position;
            to.y = 0f;
            return to.sqrMagnitude < 0.01f ? transform.rotation : Quaternion.LookRotation(to) * Quaternion.Euler(0f, awayAngle, 0f);
        }

        void OnExposed(Photo photo)
        {
            if (!ghost.Develops(photo)) return;
            EffectPlayer.PlayAt(popEffect, transform.position + Vector3.up * 2f, Quaternion.identity);
            SoundPlayer.PlayAt(popSound, transform.position);
            Popped?.Invoke(this);
            Destroy(gameObject);
        }
    }
}
