using FrameBlast.Combat;
using FrameBlast.Effects;
using UnityEngine;

namespace FrameBlast.Enemies
{
    /// <summary>
    /// 強い一撃を受けたとき、敵の動きを一瞬止めて震わせる。止まったあとに、ひるむ・倒れる動きが始まる。
    /// ゲーム全体の時間は止めない。カメラまで引っかかって、酔いやすくなるため。
    /// </summary>
    [RequireComponent(typeof(CombatTarget), typeof(EnemyMotor), typeof(EnemyAnimator))]
    public class EnemyHitStop : MonoBehaviour
    {
        [Tooltip("1 回で、最大の体力のこの割合を減らしたら、強い一撃とみなす（0〜1）。とどめは、いつも強い一撃にする")]
        [SerializeField, Range(0f, 1f)] float strongRatio = 0.3f;
        [Tooltip("止める時間（秒）")]
        [SerializeField, Min(0f)] float duration = 0.09f;
        [Tooltip("とどめのときに止める時間（秒）")]
        [SerializeField, Min(0f)] float killDuration = 0.14f;
        [Tooltip("次に止められるまでの時間（秒）。まとめて撃たれたときに、止まり続けないようにする")]
        [SerializeField, Min(0f)] float cooldown = 0.35f;
        [Tooltip("震える幅（m）")]
        [SerializeField, Min(0f)] float shakeWidth = 0.06f;
        [Tooltip("震える速さ（1 秒に往復する回数）")]
        [SerializeField, Min(0f)] float shakeFrequency = 28f;
        [Tooltip("一緒に出すエフェクト")]
        [SerializeField] OneShotEffect effect;

        CombatTarget target;
        EnemyMotor motor;
        EnemyAnimator body;
        Transform model;
        Vector3 modelPosition;
        Vector3 shakeAxis;
        float remaining;
        float total;
        float nextTime;

        /// <summary>止まっているか</summary>
        public bool IsActive => remaining > 0f;

        void Awake()
        {
            target = GetComponent<CombatTarget>();
            motor = GetComponent<EnemyMotor>();
            body = GetComponent<EnemyAnimator>();
            model = body.Model;
        }

        void OnEnable() => target.HitReceived += OnHit;

        void OnDisable()
        {
            target.HitReceived -= OnHit;
            if (IsActive) End();
        }

        void OnHit(Hit hit)
        {
            bool killed = target.Health.IsDead;
            if (!killed && (hit.Damage < target.Health.Max * strongRatio || Time.time < nextTime)) return;

            nextTime = Time.time + cooldown;
            EffectPlayer.PlayAt(effect, target.AimPoint, Quaternion.LookRotation(hit.Direction.sqrMagnitude > 0.01f ? -hit.Direction : transform.forward));
            Begin(killed ? killDuration : duration, hit.Direction);
        }

        void Begin(float time, Vector3 direction)
        {
            if (time <= 0f) return;
            if (!IsActive) modelPosition = model.localPosition;
            remaining = total = time;
            // 攻撃が来た向きに震わせる
            Vector3 flat = new Vector3(direction.x, 0f, direction.z);
            shakeAxis = flat.sqrMagnitude > 0.01f ? flat.normalized : transform.right;
            motor.IsHeld = true;
            body.SetHeld(true);
        }

        void LateUpdate()
        {
            if (!IsActive) return;
            remaining -= Time.deltaTime;
            if (remaining <= 0f)
            {
                End();
                return;
            }
            // だんだん小さく震える
            float elapsed = total - remaining;
            float offset = Mathf.Cos(elapsed * shakeFrequency * Mathf.PI * 2f) * shakeWidth * (remaining / total);
            model.localPosition = modelPosition + transform.InverseTransformVector(shakeAxis * offset);
        }

        void End()
        {
            remaining = 0f;
            model.localPosition = modelPosition;
            motor.IsHeld = false;
            body.SetHeld(false);
        }
    }
}
