using FrameBlast.Audio;
using FrameBlast.Combat;
using FrameBlast.Effects;
using FrameBlast.Enemies;
using FrameBlast.Photography;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Abilities
{
    /// <summary>
    /// 【動きを移すフィルム】動きの写った写真が当たると、その動きが敵に移る。
    /// ・回る：こまのように回って、目を回して倒れる
    /// ・すべる：当たった向きにすべっていく。壁やほかの敵にぶつかるとダメージを受けて、長く倒れる
    /// 能力を持っていなければ、何も起きない。
    /// </summary>
    [RequireComponent(typeof(EnemyBrain), typeof(CombatTarget), typeof(ModelSpin))]
    [RequireComponent(typeof(EnemyMotor), typeof(CharacterController))]
    public class EnemyMotionTransfer : MonoBehaviour
    {
        [SerializeField] CameraAbilityData requiredAbility;
        [Tooltip("動きが終わってから、次に移せるまでの時間（秒）")]
        [SerializeField, Min(0f)] float cooldown = 2f;

        [Header("回る")]
        [Tooltip("倒れている時間（秒）。写りの悪い写真のときと、良い写真のとき")]
        [SerializeField] Vector2 spinDownTime = new Vector2(3.5f, 5.5f);
        [Tooltip("回る速さ（度/秒）")]
        [SerializeField, Min(0f)] float spinSpeed = 1400f;

        [Header("すべる")]
        [Tooltip("すべる速さ（m/秒）")]
        [SerializeField, Min(0.1f)] float slideSpeed = 14f;
        [Tooltip("何にもぶつからないときに、すべる距離（m）")]
        [SerializeField, Min(0.1f)] float slideDistance = 9f;
        [Tooltip("ぶつからずに止まったときの、倒れている時間（秒）")]
        [SerializeField, Min(0f)] float slideDownTime = 2f;
        [Tooltip("ぶつかったときの、倒れている時間（秒）。写りの悪い写真のときと、良い写真のとき")]
        [SerializeField] Vector2 crashDownTime = new Vector2(3.5f, 5f);
        [Tooltip("ぶつかったときのダメージ。ほかの敵にぶつかると、相手も受ける")]
        [SerializeField, Min(0f)] float crashDamage = 20f;
        [Tooltip("ぶつけられた、ほかの敵がひるむ時間（秒）")]
        [SerializeField, Min(0f)] float crashStaggerTime = 1f;
        [SerializeField] LayerMask wallMask = ~0;

        [Header("演出")]
        [SerializeField] OneShotEffect transferEffect;
        [SerializeField] SoundData transferSound;
        [SerializeField] OneShotEffect crashEffect;
        [SerializeField] SoundData crashSound;

        static readonly RaycastHit[] hits = new RaycastHit[8];

        EnemyBrain brain;
        CombatTarget target;
        ModelSpin model;
        EnemyMotor motor;
        CharacterController body;
        PhotoMotion active;
        float activeTime;
        float readyTime;
        Vector3 slideDirection;
        float slideLeft;
        float slideQualityTime;

        void Awake()
        {
            brain = GetComponent<EnemyBrain>();
            target = GetComponent<CombatTarget>();
            model = GetComponent<ModelSpin>();
            motor = GetComponent<EnemyMotor>();
            body = GetComponent<CharacterController>();
        }

        void OnEnable() => target.PhotoReceived += OnPhotoReceived;

        void OnDisable()
        {
            target.PhotoReceived -= OnPhotoReceived;
            if (active != PhotoMotion.None) End();
        }

        void OnPhotoReceived(Photo photo, Hit hit)
        {
            if (active != PhotoMotion.None || Time.time < readyTime || !PlayerAbilities.Allows(requiredAbility) || !CanMove()) return;
            if (photo.Motion == PhotoMotion.Spin) BeginSpin(photo.QualityScale(spinDownTime));
            else if (photo.Motion == PhotoMotion.Slide) BeginSlide(hit.Direction, photo.QualityScale(crashDownTime));
        }

        /// <summary>止まっている・凍っている敵や、物のふりをしている敵には移らない</summary>
        bool CanMove()
        {
            return brain.enabled && !brain.IsStopped && brain.State != EnemyState.Immobilized && brain.State != EnemyState.Disguise;
        }

        void BeginSpin(float time)
        {
            Begin(PhotoMotion.Spin, time);
            brain.Topple(time);
            model.Fling(spinSpeed);
        }

        void BeginSlide(Vector3 direction, float crashTime)
        {
            direction.y = 0f;
            slideDirection = direction.sqrMagnitude > 0.01f ? direction.normalized : -transform.forward;
            slideLeft = slideDistance;
            slideQualityTime = crashTime;
            float time = slideDistance / slideSpeed + slideDownTime;
            Begin(PhotoMotion.Slide, time);
            brain.Topple(time);
        }

        void Begin(PhotoMotion motion, float time)
        {
            active = motion;
            activeTime = time;
            brain.CarriedMotion = motion;
            EffectPlayer.PlayAt(transferEffect, brain.BodyBounds.center, Quaternion.identity);
            SoundPlayer.PlayAt(transferSound, transform.position);
        }

        void Update()
        {
            if (active == PhotoMotion.None || brain.IsStopped) return;
            activeTime -= Time.deltaTime;
            if (activeTime <= 0f || brain.State != EnemyState.Down)
            {
                End();
                return;
            }
            if (active == PhotoMotion.Slide && slideLeft > 0f) Slide();
        }

        void Slide()
        {
            float step = slideSpeed * Time.deltaTime;
            if (TryFindWall(step, out RaycastHit wall))
            {
                Crash(wall);
                return;
            }
            motor.Dash(slideDirection, slideSpeed);
            slideLeft -= step;
            // すべり終わったら、もう「すべる」動きは写らない
            if (slideLeft <= 0f) brain.CarriedMotion = PhotoMotion.None;
        }

        /// <summary>すべる先に、壁・柱・ほかの敵があるか</summary>
        bool TryFindWall(float step, out RaycastHit wall)
        {
            float radius = body.radius * transform.lossyScale.x;
            int count = Physics.SphereCastNonAlloc(transform.TransformPoint(body.center), radius * 0.7f, slideDirection, hits, radius * 0.3f + step + 0.15f, wallMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                wall = hits[i];
                if (wall.distance <= 0f || wall.transform.IsChildOf(transform) || Mathf.Abs(wall.normal.y) > 0.7f) continue;
                if (wall.collider.GetComponentInParent<PlayerHitReceiver>() == null) return true;
            }
            wall = default;
            return false;
        }

        void Crash(RaycastHit wall)
        {
            slideLeft = 0f;
            brain.CarriedMotion = PhotoMotion.None;
            motor.Dash(slideDirection, 0f);
            EffectPlayer.PlayAt(crashEffect, wall.point, Quaternion.LookRotation(wall.normal));
            SoundPlayer.PlayAt(crashSound, wall.point);

            activeTime = slideQualityTime;
            brain.Topple(slideQualityTime);
            CombatTarget other = wall.collider.GetComponentInParent<CombatTarget>();
            if (other != null)
            {
                other.ReceiveHit(new Hit(crashDamage, Element.None, 1f, slideDirection, gameObject));
                if (other.TryGetComponent(out EnemyBrain bumped) && !bumped.Data.steadfast) bumped.Stagger(crashStaggerTime);
            }
            // 倒れてから受けるので、甲羅などに守られない
            target.ReceiveHit(new Hit(crashDamage, Element.None, 1f, slideDirection, gameObject));
        }

        void End()
        {
            active = PhotoMotion.None;
            brain.CarriedMotion = PhotoMotion.None;
            readyTime = Time.time + cooldown;
        }
    }
}
