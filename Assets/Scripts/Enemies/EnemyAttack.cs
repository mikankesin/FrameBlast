using FrameBlast.Audio;
using FrameBlast.Photography;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Enemies
{
    /// <summary>
    /// 敵の攻撃 1 種類。EnemyBrain が、届く距離と待ち時間を見て選び、始める。
    /// 攻撃の中身（跳びかかる・弾を撃つなど）は、これを継承して作る。
    /// </summary>
    public abstract class EnemyAttack : MonoBehaviour
    {
        [Tooltip("Animator Controller の状態の名前")]
        [SerializeField] string animationState = "Attack";
        [Tooltip("動きの速さの倍率。遅くすると、振りかぶりが長くなって、よけやすくなる")]
        [SerializeField, Range(0.3f, 2f)] float animationSpeed = 1f;
        [Tooltip("攻撃が終わるまでの時間（秒）")]
        [SerializeField, Min(0.05f)] float duration = 0.9f;
        [Tooltip("始まってからこの時間（秒）までは、相手の方を向き続ける。過ぎたら向きを変えないので、横によければ当たらない")]
        [SerializeField, Min(0f)] float trackTime = 0.25f;
        [Tooltip("次に使えるまでの時間の範囲（秒）")]
        [SerializeField] Vector2 cooldown = new Vector2(1.5f, 2.5f);
        [Tooltip("使える距離の範囲（m）")]
        [SerializeField] Vector2 range = new Vector2(0f, 2.5f);

        [Header("音")]
        [Tooltip("攻撃の音（体当たり・かみつくなど）。弾の音は、弾のプレハブの方で決める")]
        [SerializeField] SoundData sound;
        [Tooltip("音を鳴らす時間（始まってからの秒）")]
        [SerializeField, Min(0f)] float soundTime = 0.3f;

        [Header("威力")]
        [Tooltip("プレイヤーに与えるダメージ")]
        [SerializeField, Min(0f)] protected float damage = 10f;

        static readonly Collider[] overlaps = new Collider[32];

        float readyTime;
        bool hasSounded;

        public string AnimationState => animationState;
        public float AnimationSpeed => animationSpeed;
        public float Duration => duration;
        public float TrackTime => trackTime;

        /// <summary>始まってからの時間（秒）</summary>
        protected float Elapsed { get; private set; }

        /// <summary>今、写真に写る動き（突進・回転）</summary>
        public virtual PhotoMotion Motion => PhotoMotion.None;

        /// <summary>今だけ使わせないか（姿を消しているヌシなど）</summary>
        public bool IsSuppressed { get; set; }

        /// <summary>この距離で、今使えるか</summary>
        public bool CanUse(float distance) => !IsSuppressed && Time.time >= readyTime && distance >= range.x && distance <= range.y;

        public void Begin()
        {
            Elapsed = 0f;
            hasSounded = false;
            OnBegin();
        }

        /// <summary>攻撃を進める。終わったら true</summary>
        public bool Tick(PlayerHitReceiver target)
        {
            Elapsed += Time.deltaTime;
            if (!hasSounded && Elapsed >= soundTime)
            {
                hasSounded = true;
                SoundPlayer.PlayAt(sound, transform.position);
            }
            OnTick(target);
            if (Elapsed < duration) return false;
            StartCooldown();
            return true;
        }

        /// <summary>途中でやめる（ひるんだときなど）</summary>
        public void Cancel()
        {
            OnCancel();
            StartCooldown();
        }

        void StartCooldown()
        {
            readyTime = Time.time + Random.Range(cooldown.x, cooldown.y);
        }

        /// <summary>丸い範囲に、相手の体が入っているか</summary>
        protected static bool Touches(PlayerHitReceiver target, Vector3 center, float radius)
        {
            if (target == null) return false;
            int count = Physics.OverlapSphereNonAlloc(center, radius, overlaps, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
                if (overlaps[i].transform.IsChildOf(target.transform)) return true;
            return false;
        }

        protected abstract void OnBegin();
        protected abstract void OnTick(PlayerHitReceiver target);

        /// <summary>途中でやめたときの後始末</summary>
        protected virtual void OnCancel() { }
    }
}
