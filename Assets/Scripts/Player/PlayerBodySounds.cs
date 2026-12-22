using FrameBlast.Audio;
using FrameBlast.Combat;
using FrameBlast.Skills;
using UnityEngine;

namespace FrameBlast.Player
{
    /// <summary>
    /// プレイヤーの体の音（足音・ジャンプ・着地・回避・攻撃を受けた）と声。
    /// 足音は、モデルの足が下りた瞬間に鳴らすので、歩く速さやアニメーションが変わっても合う。
    /// </summary>
    [RequireComponent(typeof(PlayerMovement), typeof(PlayerHitReceiver), typeof(PlayerSkills))]
    [RequireComponent(typeof(Health))]
    public class PlayerBodySounds : MonoBehaviour
    {
        /// <summary>これより遅いときは、足音を鳴らさない（m/秒）</summary>
        const float MinStepSpeed = 0.5f;

        [Header("足音")]
        [Tooltip("モデルの Animator（Humanoid）。足の骨を調べるのに使う")]
        [SerializeField] Animator animator;
        [SerializeField] GroundSounds groundSounds;
        [Tooltip("足の骨がこの高さ（足元から、m）より下りたら、足が着いたとみなす")]
        [SerializeField, Min(0f)] float plantHeight = 0.12f;
        [Tooltip("着いたあと、これだけ上がったら、足を上げたとみなす（m）")]
        [SerializeField, Min(0f)] float liftHeight = 0.05f;

        [Header("動き")]
        [SerializeField] SoundData jump;
        [SerializeField] SoundData land;
        [Tooltip("水に落ちたとき")]
        [SerializeField] SoundData splash;
        [Tooltip("これより遅く地面に着いたときは、着地の音を鳴らさない（m/秒）")]
        [SerializeField, Min(0f)] float minLandSpeed = 4f;
        [SerializeField] SoundData dodge;
        [Tooltip("攻撃を受けた")]
        [SerializeField] SoundData hurt;

        [Header("声")]
        [SerializeField] SoundData jumpVoice;
        [SerializeField] SoundData hurtVoice;
        [SerializeField] SoundData skillVoice;
        [Tooltip("体力がなくなって倒れた。このときは hurtVoice は鳴らさない")]
        [SerializeField] SoundData defeatVoice;

        PlayerMovement movement;
        PlayerHitReceiver receiver;
        PlayerSkills skills;
        Health health;
        CharacterController body;
        Transform leftFoot;
        Transform rightFoot;
        bool leftLifted;
        bool rightLifted;

        void Awake()
        {
            movement = GetComponent<PlayerMovement>();
            receiver = GetComponent<PlayerHitReceiver>();
            skills = GetComponent<PlayerSkills>();
            health = GetComponent<Health>();
            body = GetComponent<CharacterController>();
            leftFoot = animator.GetBoneTransform(HumanBodyBones.LeftFoot);
            rightFoot = animator.GetBoneTransform(HumanBodyBones.RightFoot);
        }

        void OnEnable()
        {
            movement.Jumped += OnJumped;
            movement.Landed += OnLanded;
            movement.Dodged += OnDodged;
            receiver.HitTaken += OnHitTaken;
            skills.Used += OnSkillUsed;
        }

        void OnDisable()
        {
            movement.Jumped -= OnJumped;
            movement.Landed -= OnLanded;
            movement.Dodged -= OnDodged;
            receiver.HitTaken -= OnHitTaken;
            skills.Used -= OnSkillUsed;
        }

        // 足の骨は、アニメーションが動いたあとに見る
        void LateUpdate()
        {
            if (Time.deltaTime <= 0f) return;
            bool walking = movement.IsGrounded && !movement.IsDodging && movement.HorizontalVelocity.sqrMagnitude > MinStepSpeed * MinStepSpeed;
            bool stepped = Plants(leftFoot, ref leftLifted) | Plants(rightFoot, ref rightLifted);
            if (stepped && walking) SoundPlayer.Play(FindGroundSound());
        }

        /// <summary>上がっていた足が、このフレームに下りたか</summary>
        bool Plants(Transform foot, ref bool lifted)
        {
            float height = foot.position.y - transform.position.y;
            if (lifted && height < plantHeight)
            {
                lifted = false;
                return true;
            }
            if (height > plantHeight + liftHeight) lifted = true;
            return false;
        }

        SoundData FindGroundSound()
        {
            Collider ground = null;
            float groundHeight = float.NegativeInfinity;
            // 自分に当たらないように、足元の少し上から、ほかの物だけを探す
            foreach (RaycastHit hit in Physics.RaycastAll(transform.position + Vector3.up * 0.3f, Vector3.down, 0.8f, ~0, QueryTriggerInteraction.Ignore))
            {
                if (hit.collider == body || hit.transform.IsChildOf(transform)) continue;
                if (hit.point.y <= groundHeight) continue;
                ground = hit.collider;
                groundHeight = hit.point.y;
            }
            return groundSounds.Find(transform.position, ground);
        }

        void OnJumped()
        {
            SoundPlayer.Play(jump);
            SoundPlayer.Play(jumpVoice);
        }

        void OnLanded(float speed)
        {
            if (speed < minLandSpeed) return;
            SoundPlayer.Play(WaterSurface.IsUnderWater(transform.position) ? splash : land);
            SoundPlayer.Play(FindGroundSound());
        }

        void OnDodged() => SoundPlayer.Play(dodge);

        void OnSkillUsed() => SoundPlayer.Play(skillVoice);

        void OnHitTaken(Hit hit)
        {
            SoundPlayer.Play(hurt);
            SoundPlayer.Play(health.IsDead ? defeatVoice : hurtVoice);
        }
    }
}
