using UnityEngine;

namespace FrameBlast.Player
{
    /// <summary>
    /// プレイヤーの動きを Animator に伝える。
    /// ・PlayerMovement の水平方向の速さを、Animator の Speed（メートル/秒）に入れる
    /// アニメーションの選び方（待機・歩き・走り）は Animator Controller 側の Blend Tree に任せる。
    /// </summary>
    [RequireComponent(typeof(PlayerMovement))]
    public class PlayerAnimator : MonoBehaviour
    {
        static readonly int SpeedId = Animator.StringToHash("Speed");

        [Tooltip("動かす Animator。空なら子オブジェクトから探す")]
        [SerializeField] Animator animator;

        [Tooltip("Speed が目標の値に追いつくまでの時間（秒）。大きいほどアニメーションの切り替えがゆっくりになる")]
        [SerializeField, Min(0f)] float speedDampTime = 0.05f;

        PlayerMovement movement;

        void Awake()
        {
            movement = GetComponent<PlayerMovement>();
            if (animator == null) animator = GetComponentInChildren<Animator>();
        }

        void Update()
        {
            if (animator == null) return;

            float speed = movement.HorizontalVelocity.magnitude;
            animator.SetFloat(SpeedId, speed, speedDampTime, Time.deltaTime);
        }
    }
}
