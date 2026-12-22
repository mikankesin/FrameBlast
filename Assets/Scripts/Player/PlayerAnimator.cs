using UnityEngine;

namespace FrameBlast.Player
{
    /// <summary>
    /// プレイヤーの動きを Animator に伝える。
    /// ・Speed：水平方向の速さ（m/秒）。待機・歩き・走りの切り替えに使う
    /// ・Airborne：空中にいるか。地上と空中の切り替えに使う
    /// ・AirTime：空中ポーズの再生位置（0〜1）。上昇中→頂点→落下中を、上下の速さで選ぶ
    /// ・Dodging：回避中か
    /// ・DodgeTime：回避アニメーションの再生位置（0〜1）。回避の進み具合で選ぶ
    /// ・Down：体力がなくなって倒れているか
    /// どのアニメーションをどう切り替えるかは、Animator Controller 側に任せる。
    /// </summary>
    [RequireComponent(typeof(PlayerMovement))]
    public class PlayerAnimator : MonoBehaviour
    {
        static readonly int SpeedId = Animator.StringToHash("Speed");
        static readonly int AirborneId = Animator.StringToHash("Airborne");
        static readonly int AirTimeId = Animator.StringToHash("AirTime");
        static readonly int DodgingId = Animator.StringToHash("Dodging");
        static readonly int DodgeTimeId = Animator.StringToHash("DodgeTime");
        static readonly int DownId = Animator.StringToHash("Down");

        [Tooltip("動かす Animator。空なら子オブジェクトから探す")]
        [SerializeField] Animator animator;

        [Tooltip("Speed が目標の値に追いつくまでの時間（秒）。大きいほどアニメーションの切り替えがゆっくりになる")]
        [SerializeField, Min(0f)] float speedDampTime = 0.05f;

        [Header("空中ポーズ（ジャンプのアニメーションのどこを使うか。0〜1）")]
        [Tooltip("跳んだ瞬間（いちばん速く上昇しているとき）に見せる位置")]
        [SerializeField, Range(0f, 1f)] float airRiseTime = 0.22f;
        [Tooltip("ジャンプの速さと同じ速さで落ちているときに見せる位置")]
        [SerializeField, Range(0f, 1f)] float airFallTime = 0.55f;

        [Header("回避ポーズ（回避のアニメーションのどこを使うか。0〜1）")]
        [Tooltip("回避を始めた瞬間に見せる位置")]
        [SerializeField, Range(0f, 1f)] float dodgeStartTime = 0.2f;
        [Tooltip("回避が終わる瞬間に見せる位置")]
        [SerializeField, Range(0f, 1f)] float dodgeEndTime = 0.95f;

        PlayerMovement movement;
        PlayerDefeat defeat;

        void Awake()
        {
            movement = GetComponent<PlayerMovement>();
            defeat = GetComponent<PlayerDefeat>();
            if (animator == null) animator = GetComponentInChildren<Animator>();
        }

        void Update()
        {
            if (animator == null) return;

            float speed = movement.HorizontalVelocity.magnitude;
            animator.SetFloat(SpeedId, speed, speedDampTime, Time.deltaTime);

            animator.SetBool(AirborneId, movement.IsAirborne);

            // 上向きにジャンプの速さ → airRiseTime、0（頂点）→ 真ん中、下向きにジャンプの速さ → airFallTime
            float jumpSpeed = Mathf.Max(movement.JumpSpeed, 0.01f);
            float phase = Mathf.InverseLerp(jumpSpeed, -jumpSpeed, movement.VerticalVelocity);
            animator.SetFloat(AirTimeId, Mathf.Lerp(airRiseTime, airFallTime, phase));

            animator.SetBool(DodgingId, movement.IsDodging);
            animator.SetFloat(DodgeTimeId, Mathf.Lerp(dodgeStartTime, dodgeEndTime, movement.DodgeProgress));

            animator.SetBool(DownId, defeat != null && defeat.IsDown);
        }
    }
}
