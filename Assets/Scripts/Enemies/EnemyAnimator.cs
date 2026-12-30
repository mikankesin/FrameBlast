using UnityEngine;

namespace FrameBlast.Enemies
{
    /// <summary>
    /// 敵のアニメーションの切り替え。
    /// どの敵の Animator Controller にも、同じ名前の状態（Locomotion・Notice・Flinch・Down・Die と、攻撃ごとの状態）を用意する。
    /// </summary>
    public class EnemyAnimator : MonoBehaviour
    {
        public const string Locomotion = "Locomotion";
        public const string Notice = "Notice";
        public const string Flinch = "Flinch";
        public const string Down = "Down";
        public const string Die = "Die";

        static readonly int SpeedId = Animator.StringToHash("Speed");

        [SerializeField] Animator animator;
        [SerializeField] EnemyMotor motor;
        [Tooltip("状態を切り替えるときに、前の動きと混ぜる時間（秒）")]
        [SerializeField, Min(0f)] float blendTime = 0.1f;

        bool isFrozen;
        bool isHeld;
        bool isStopped;
        float playSpeed = 1f;

        /// <summary>動く見た目（モデル）</summary>
        public Transform Model => animator.transform;

        void Update()
        {
            animator.SetFloat(SpeedId, motor.Speed, 0.1f, Time.deltaTime);
        }

        /// <summary>state の動きに切り替える。speed は、その動きだけの速さの倍率（大ぶりの攻撃を、ゆっくり振りかぶるなど）</summary>
        public void Play(string state, float speed = 1f)
        {
            playSpeed = speed;
            UpdateSpeed();
            animator.CrossFadeInFixedTime(state, blendTime, 0, 0f);
        }

        /// <summary>アニメーションの計算を休む。今の姿勢のまま止まり、戻すと続きから動く</summary>
        public void SetPaused(bool paused)
        {
            animator.enabled = !paused;
            enabled = !paused;
        }

        /// <summary>動きを止める（凍結）</summary>
        public void SetFrozen(bool frozen)
        {
            isFrozen = frozen;
            UpdateSpeed();
        }

        /// <summary>動きを一瞬止める（強い一撃を受けたとき）。凍結とは別に数えるので、戻しても凍結は解けない</summary>
        public void SetHeld(bool held)
        {
            isHeld = held;
            UpdateSpeed();
        }

        /// <summary>写真に撮られて、今の姿勢のまま止まる。凍結や一瞬の止まりとは別に数える</summary>
        public void SetStopped(bool stopped)
        {
            isStopped = stopped;
            UpdateSpeed();
        }

        void UpdateSpeed()
        {
            animator.speed = isFrozen || isHeld || isStopped ? 0f : playSpeed;
        }
    }
}
