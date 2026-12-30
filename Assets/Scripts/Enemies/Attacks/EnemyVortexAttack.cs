using FrameBlast.Audio;
using FrameBlast.Combat;
using FrameBlast.Effects;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Enemies
{
    /// <summary>
    /// 吸い込み渦。相手をじわじわ引き寄せたあと、中心で弾ける。外へ走れば逃げられる。
    /// 吸い込んでいる間に、まとまったダメージを与えると止まり、大きく体勢を崩す。
    /// </summary>
    [RequireComponent(typeof(CombatTarget), typeof(EnemyBrain))]
    public class EnemyVortexAttack : EnemyGroundAttack
    {
        [Header("吸い込み")]
        [Tooltip("吸い込む時間の範囲（始まってからの秒）")]
        [SerializeField] Vector2 pullWindow = new Vector2(0.6f, 2.6f);
        [Tooltip("引き寄せる速さ（m/秒）。中心に近いほど、この速さに近づく。走れば逃げられるくらいにする")]
        [SerializeField, Min(0f)] float pullSpeed = 3.4f;
        [Tooltip("引き寄せる距離（m）")]
        [SerializeField, Min(1f)] float pullRadius = 11f;
        [Tooltip("渦の中心（敵から見た位置、m）")]
        [SerializeField] Vector3 center = Vector3.zero;
        [SerializeField] VortexView view;

        [Header("弾ける")]
        [Tooltip("吸い込み終わってから、弾けるまでの時間（秒）")]
        [SerializeField, Min(0f)] float burstDelay = 0.35f;
        [Tooltip("弾けて当たる広さ（半径、m）")]
        [SerializeField, Min(0.5f)] float burstRadius = 4f;
        [SerializeField, Min(0f)] float burstSize = 2f;
        [SerializeField] SoundData burstSound;

        [Header("止め方")]
        [Tooltip("吸い込んでいる間に、最大体力のこの割合だけ減らすと止まる。0 なら止まらない")]
        [SerializeField, Range(0f, 1f)] float stopRatio = 0.06f;
        [Tooltip("止められたときに、倒れている時間（秒）")]
        [SerializeField, Min(0f)] float stoppedTime = 3.5f;

        CombatTarget body;
        EnemyBrain brain;
        VortexView current;
        float taken;
        bool isPulling;
        bool hasBurst;

        Vector3 Center => transform.TransformPoint(center);
        float BurstTime => pullWindow.y + burstDelay;

        protected override void Awake()
        {
            base.Awake();
            body = GetComponent<CombatTarget>();
            brain = GetComponent<EnemyBrain>();
        }

        void OnEnable() => body.HitReceived += OnHit;

        void OnDisable()
        {
            body.HitReceived -= OnHit;
            EndPull();
        }

        protected override void OnBegin()
        {
            base.OnBegin();
            taken = 0f;
            hasBurst = false;
        }

        protected override void OnCancel()
        {
            base.OnCancel();
            EndPull();
        }

        protected override void OnTick(PlayerHitReceiver target)
        {
            if (!hasBurst && !isPulling && Elapsed >= pullWindow.x && Elapsed < pullWindow.y) StartPull();
            if (isPulling)
            {
                Pull(target);
                if (Elapsed >= pullWindow.y) EndPull();
            }
            if (hasBurst || Elapsed < BurstTime) return;
            hasBurst = true;
            SoundPlayer.PlayAt(burstSound, Center);
            Burst(OnGround(Center) + Vector3.up * 0.6f, burstSize);
            if (IsStandingIn(target, OnGround(Center), burstRadius)) target.ReceiveHit(CreateHit(Flat(target.transform.position - Center).normalized));
        }

        void StartPull()
        {
            isPulling = true;
            Vector3 ground = OnGround(Center);
            AddMarker().ShowSector(ground, transform.rotation, 0f, burstRadius, 360f, WarningColor, BurstTime - Elapsed, 0.05f);
            if (view != null)
            {
                current = Instantiate(view, ground, Quaternion.identity);
                current.Show(pullRadius, ElementColors.For(Element));
            }
        }

        void Pull(PlayerHitReceiver target)
        {
            if (target == null || !target.TryGetComponent(out PlayerMovement movement)) return;
            Vector3 to = Flat(Center - target.transform.position);
            float distance = to.magnitude;
            if (distance > pullRadius || distance < 0.6f) return;
            float strength = Mathf.Lerp(1f, 0.55f, distance / pullRadius) * Mathf.Clamp01((Elapsed - pullWindow.x) * 2.5f);
            movement.Drag(to / distance * pullSpeed * strength);
        }

        void EndPull()
        {
            isPulling = false;
            if (current != null) current.Stop();
            current = null;
        }

        void OnHit(Hit hit)
        {
            if (!isPulling || stopRatio <= 0f) return;
            taken += hit.Damage;
            if (taken < body.Health.Max * stopRatio) return;
            taken = 0f;
            brain.Topple(stoppedTime);
        }
    }
}
