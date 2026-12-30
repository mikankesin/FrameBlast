using FrameBlast.Audio;
using FrameBlast.Combat;
using FrameBlast.Effects;
using UnityEngine;

namespace FrameBlast.Skills
{
    /// <summary>
    /// 一緒に戦う仲間 1 体の土台。出てくる・敵を選ぶ・帰るを受け持ち、動き方と攻撃は継承した側が決める。
    /// 敵に狙われず、弾にも当たらず、写真にも写らない（CombatTarget・PhotoSubject を付けない）。
    /// </summary>
    public abstract class Companion : MonoBehaviour
    {
        /// <summary>出てくるとき・帰るときに、大きさを変える時間（秒）</summary>
        const float AppearTime = 0.35f;
        const float LeaveTime = 0.45f;
        /// <summary>狙う敵を選び直す間隔（秒）</summary>
        const float SearchInterval = 0.25f;

        [Header("見た目")]
        [Tooltip("大きさを変えて、出し入れするもの")]
        [SerializeField] Transform model;
        [Tooltip("属性の色に染めるもの（光の跡・足元の輪）")]
        [SerializeField] Renderer[] tintRenderers = new Renderer[0];
        [Tooltip("属性の色の明るさ")]
        [SerializeField, Min(0f)] float brightness = 2f;
        [Tooltip("出てくるときに出すもの")]
        [SerializeField] OneShotEffect appearEffect;
        [Tooltip("帰るときに出すもの")]
        [SerializeField] OneShotEffect leaveEffect;
        [Tooltip("帰るときに出すものの大きさの倍率")]
        [SerializeField, Min(0f)] float leaveScale = 1f;

        [Header("音")]
        [SerializeField] SoundData attackSound;

        Vector3 fullScale;
        float age;
        float nextSearchTime;
        bool isLeaving;

        protected SkillCompanions Group { get; private set; }
        protected SkillCast Cast { get; private set; }
        protected Transform Caster => Cast.Caster;
        /// <summary>何番目の仲間か（並ぶ場所を分けるのに使う）</summary>
        protected int Index { get; private set; }
        protected int Count { get; private set; }

        /// <summary>戦っている敵。いなければ null</summary>
        public CombatTarget Target { get; private set; }

        public void Join(SkillCompanions group, SkillCast cast, int index, int count)
        {
            Group = group;
            Cast = cast;
            Index = index;
            Count = count;
            fullScale = model.localScale * cast.Reach;
            OnJoin();
            Appear();
        }

        /// <summary>その場に出てくる</summary>
        protected void Appear()
        {
            age = 0f;
            UpdateScale();
            PlayEffect(appearEffect, 1f);
        }

        /// <summary>帰る</summary>
        public void Leave()
        {
            if (isLeaving) return;
            isLeaving = true;
            age = 0f;
            Target = null;
            PlayEffect(leaveEffect, leaveScale);
            OnLeave();
        }

        void Update()
        {
            age += Time.deltaTime;
            UpdateScale();
            if (isLeaving)
            {
                if (age >= LeaveTime) Destroy(gameObject);
                return;
            }

            if (Time.time >= nextSearchTime || !IsValid(Target))
            {
                nextSearchTime = Time.time + SearchInterval;
                if (CanChangeTarget || !IsValid(Target)) Target = Group.FindTarget(this);
            }
            Act();
        }

        void UpdateScale()
        {
            float amount = isLeaving ? Mathf.Clamp01(1f - age / LeaveTime) : Mathf.Clamp01(age / AppearTime);
            amount = Mathf.SmoothStep(0f, 1f, amount);
            model.localScale = fullScale * amount;
            ElementTint.Apply(tintRenderers, Cast.Element, brightness, amount);
        }

        void PlayEffect(OneShotEffect effect, float scale)
        {
            EffectPlayer.PlayAt(effect, transform.position, Quaternion.identity, scale, ElementColors.For(Cast.Element));
        }

        static bool IsValid(CombatTarget target) => target != null && target.isActiveAndEnabled && !target.Health.IsDead && !target.IsConcealed;

        protected void PlayAttackSound() => SoundPlayer.PlayAt(attackSound, transform.position);

        protected static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);

        /// <summary>target の体の太さ（半径、m）</summary>
        protected static float RadiusOf(CombatTarget target)
        {
            Vector3 extents = target.GetBounds().extents;
            return (extents.x + extents.z) * 0.5f;
        }

        /// <summary>狙う敵を変えてよいか。攻撃の途中は false にする</summary>
        protected abstract bool CanChangeTarget { get; }
        protected abstract void OnJoin();
        protected abstract void OnLeave();
        /// <summary>毎フレームの動き。Target がいれば戦い、いなければプレイヤーについていく</summary>
        protected abstract void Act();
    }
}
