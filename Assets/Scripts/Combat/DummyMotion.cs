using DG.Tweening;
using UnityEngine;

namespace FrameBlast.Combat
{
    /// <summary>練習用の的（かかし）の動き。当たると揺れ、倒れると後ろへ傾き、体力が戻ると起き上がる</summary>
    [RequireComponent(typeof(Health))]
    public class DummyMotion : MonoBehaviour
    {
        [Tooltip("揺らすもの。足もとを軸に回る")]
        [SerializeField] Transform model;
        [Header("当たったとき")]
        [Tooltip("揺れる角度（度）")]
        [SerializeField, Range(0f, 45f)] float swayAngle = 9f;
        [SerializeField, Min(0.05f)] float swayTime = 0.7f;
        [Header("倒れたとき")]
        [SerializeField, Range(0f, 90f)] float fallAngle = 62f;
        [SerializeField, Min(0.05f)] float fallTime = 0.45f;
        [SerializeField, Min(0.05f)] float riseTime = 0.6f;

        Health health;
        bool isDown;

        void Awake()
        {
            health = GetComponent<Health>();
        }

        void OnEnable()
        {
            health.Damaged += OnDamaged;
        }

        void OnDisable()
        {
            health.Damaged -= OnDamaged;
            model.DOKill();
            model.localRotation = Quaternion.identity;
            isDown = false;
        }

        void Update()
        {
            if (isDown == health.IsDead) return;
            isDown = health.IsDead;
            if (isDown) Turn(new Vector3(-fallAngle, 0f, 0f), fallTime, Ease.InQuad);
            else Turn(Vector3.zero, riseTime, Ease.OutBack);
        }

        void OnDamaged(float amount)
        {
            if (!health.IsDead && !isDown) Sway();
        }

        void Turn(Vector3 angles, float time, Ease ease)
        {
            model.DOKill();
            model.DOLocalRotate(angles, time).SetEase(ease).SetLink(gameObject);
        }

        void Sway()
        {
            model.DOKill();
            model.localRotation = Quaternion.identity;
            model.DOPunchRotation(new Vector3(-swayAngle, 0f, swayAngle * 0.4f), swayTime, 5, 0.6f).SetLink(gameObject);
        }
    }
}
