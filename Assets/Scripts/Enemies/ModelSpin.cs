using UnityEngine;

namespace FrameBlast.Enemies
{
    /// <summary>敵の見た目（モデル）だけを、こまのように回す。止めると、だんだん遅くなって正面に戻る。体の向きは変えない</summary>
    [RequireComponent(typeof(EnemyAnimator), typeof(EnemyBrain))]
    public class ModelSpin : MonoBehaviour
    {
        [Tooltip("回り始め・回り終わりの勢い（度/秒²）")]
        [SerializeField, Min(1f)] float acceleration = 1400f;
        [Tooltip("回り終わってから、正面に戻る速さ（度/秒）")]
        [SerializeField, Min(1f)] float returnSpeed = 420f;

        EnemyBrain brain;
        Transform model;
        Quaternion rest;
        float target;
        float speed;
        float angle;

        void Awake()
        {
            brain = GetComponent<EnemyBrain>();
            model = GetComponent<EnemyAnimator>().Model;
            rest = model.localRotation;
        }

        /// <summary>degreesPerSecond の速さで回す。0 で止める</summary>
        public void Spin(float degreesPerSecond) => target = degreesPerSecond;

        /// <summary>すぐに degreesPerSecond の速さになり、そのままだんだん遅くなって止まる</summary>
        public void Fling(float degreesPerSecond)
        {
            speed = degreesPerSecond;
            target = 0f;
        }

        void LateUpdate()
        {
            if (brain.IsStopped || (target == 0f && speed == 0f && angle == 0f)) return;
            speed = Mathf.MoveTowards(speed, target, acceleration * Time.deltaTime);
            if (speed != 0f) angle = Mathf.Repeat(angle + speed * Time.deltaTime, 360f);
            else angle = Mathf.Repeat(Mathf.MoveTowardsAngle(angle, 0f, returnSpeed * Time.deltaTime), 360f);
            model.localRotation = rest * Quaternion.Euler(0f, angle, 0f);
        }
    }
}
