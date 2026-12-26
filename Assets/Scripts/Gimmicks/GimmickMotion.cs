using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Gimmicks
{
    /// <summary>
    /// 動く仕掛けの土台（動く床・歯車・振り子）。
    /// ・PauseFor で、しばらく止まる（撮られたとき）
    /// ・力がない間（isPowered = false）は止まっている。動きの写真を当てると動き出す
    /// 止まる・動き出すときは、少しだけ時間をかけてなめらかにする。
    /// </summary>
    [DefaultExecutionOrder(-50)]
    public abstract class GimmickMotion : MonoBehaviour, IPhotoMotion
    {
        [Tooltip("始まりから動いているか。外すと、動きの写真を当てるまで止まっている")]
        [SerializeField] bool isPowered = true;
        [Tooltip("止まる・動き出すのにかかる時間（秒）")]
        [SerializeField, Min(0.01f)] float easeTime = 0.18f;

        float pausedUntil;
        float speed;

        /// <summary>撮ると写真に残る、動きの種類</summary>
        public abstract PhotoMotion Kind { get; }
        public bool IsPowered { get => isPowered; set => isPowered = value; }
        /// <summary>また動き出すまでの時間（秒）。止められていなければ 0</summary>
        public float PauseLeft => Mathf.Max(0f, pausedUntil - Time.time);
        public bool IsMoving => isPowered && PauseLeft <= 0f;
        public PhotoMotion CurrentMotion => IsMoving ? Kind : PhotoMotion.None;

        /// <summary>今から seconds 秒、止める</summary>
        public void PauseFor(float seconds) => pausedUntil = Mathf.Max(pausedUntil, Time.time + seconds);

        protected virtual void Awake()
        {
            speed = IsMoving ? 1f : 0f;
        }

        void Update()
        {
            speed = Mathf.MoveTowards(speed, IsMoving ? 1f : 0f, Time.deltaTime / easeTime);
            if (speed > 0f) Advance(Time.deltaTime * speed);
        }

        /// <summary>deltaTime 秒の分だけ動かす</summary>
        protected abstract void Advance(float deltaTime);
    }
}
