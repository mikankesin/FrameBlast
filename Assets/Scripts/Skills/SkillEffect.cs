using System.Collections.Generic;
using FrameBlast.Audio;
using FrameBlast.Combat;
using FrameBlast.Effects;
using UnityEngine;

namespace FrameBlast.Skills
{
    /// <summary>
    /// 技の土台。プレハブに付け、PlayerSkills が作って Play を呼ぶ。
    /// 動きと当たり判定は、これを継承して作る。見た目は属性の色に染まる。
    /// </summary>
    public abstract class SkillEffect : MonoBehaviour
    {
        /// <summary>地面のエフェクトを浮かせる高さ（m）。草や小さなでこぼこに埋もれないようにする</summary>
        const float GroundOffset = 0.12f;

        static readonly Collider[] overlaps = new Collider[64];

        [Header("見た目")]
        [Tooltip("属性の色に染めるもの")]
        [SerializeField] Renderer[] tintRenderers = new Renderer[0];
        [Tooltip("色の明るさ")]
        [SerializeField, Min(0f)] float brightness = 2f;

        [Header("エフェクト")]
        [Tooltip("使った瞬間に、手元に出すもの。空なら出さない")]
        [SerializeField] OneShotEffect castEffect;
        [Tooltip("敵に当たった瞬間のエフェクトの組。空なら出さない")]
        [SerializeField] ImpactEffectSet impactEffects;
        [Tooltip("当たった瞬間のエフェクトの大きさの倍率")]
        [SerializeField, Min(0f)] float impactScale = 0.8f;

        [Header("音")]
        [Tooltip("使ったときの音")]
        [SerializeField] SoundData castSound;

        protected SkillCast Cast { get; private set; }
        /// <summary>技の大きさと、当たる広さの倍率</summary>
        protected float Reach => Cast.Reach;

        /// <summary>出している間、次の技を使えなくするか</summary>
        public virtual bool IsBusy => false;

        /// <summary>しばらく残って働く技か（仲間）。残っている間に、別の仲間を呼ぶと入れ替わる</summary>
        public virtual bool IsLasting => false;

        /// <summary>残っている技を、途中で終わらせる</summary>
        public virtual void Dismiss() { }

        public void Play(SkillCast cast)
        {
            Cast = cast;
            SetIntensity(1f);
            SoundPlayer.PlayAt(castSound, transform.position);
            Vector3 origin = CastPosition;
            Vector3 forward = cast.AimPoint - origin;
            PlayEffect(castEffect, origin, forward.sqrMagnitude > 0.01f ? Quaternion.LookRotation(forward) : transform.rotation);
            OnPlay();
        }

        protected abstract void OnPlay();

        /// <summary>見た目の濃さを変える（0 で見えなくなる）</summary>
        protected void SetIntensity(float intensity) => ElementTint.Apply(tintRenderers, Cast.Element, brightness, intensity);

        /// <summary>使った瞬間のエフェクトを出す位置</summary>
        protected virtual Vector3 CastPosition => Cast.Muzzle.position;

        /// <summary>属性の色に染めたエフェクトを出す</summary>
        protected void PlayEffect(OneShotEffect effect, Vector3 position, Quaternion rotation, float scale = 1f)
        {
            EffectPlayer.PlayAt(effect, position, rotation, scale, ElementColors.For(Cast.Element));
        }

        /// <summary>point の真下の地面に、坂に沿わせてエフェクトを出す。地面がなければ出さない</summary>
        protected void PlayGroundEffect(OneShotEffect effect, Vector3 point, float scale = 1f)
        {
            if (!Cast.TryFindGround(point, out float ground, out Vector3 normal)) return;
            Vector3 position = new Vector3(point.x, ground, point.z) + normal * GroundOffset;
            PlayEffect(effect, position, Quaternion.FromToRotation(Vector3.up, normal), scale);
        }

        /// <summary>爆発などで、属性のエフェクトを大きく出す</summary>
        protected void PlayElementBurst(Vector3 point, float scale)
        {
            if (impactEffects != null) impactEffects.PlayBurst(Cast.Element, point, scale);
        }

        /// <summary>target に当てて、当たったところにエフェクトを出す。scale は威力にかける割合</summary>
        protected void HitTarget(CombatTarget target, Vector3 point, Vector3 direction, float scale = 1f)
        {
            target.ReceiveHit(Cast.CreateHit(direction, scale));
            if (impactEffects != null) impactEffects.PlayHit(Cast.Element, point, direction, impactScale);
        }

        /// <summary>丸い範囲の中の敵に当てる。already に入っている敵には当てず、当てた敵を加える。scale は威力にかける割合</summary>
        protected void HitInSphere(Vector3 center, float radius, HashSet<CombatTarget> already, float scale = 1f)
        {
            int count = Physics.OverlapSphereNonAlloc(center, radius, overlaps, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                CombatTarget target = overlaps[i].GetComponentInParent<CombatTarget>();
                if (target == null || !already.Add(target)) continue;
                Vector3 direction = target.AimPoint - center;
                direction = direction.sqrMagnitude > 0.01f ? direction.normalized : Vector3.up;
                HitTarget(target, NearestPoint(overlaps[i], center), direction, scale);
            }
        }

        /// <summary>collider の表面で、point にいちばん近いところ</summary>
        protected static Vector3 NearestPoint(Collider collider, Vector3 point)
        {
            // へこみのある形は、表面を求められない
            bool isConcave = collider is MeshCollider mesh && !mesh.convex;
            return isConcave ? collider.bounds.ClosestPoint(point) : collider.ClosestPoint(point);
        }

        /// <summary>技をさえぎる物か（地面や壁。敵・プレイヤー・弾は通す）</summary>
        protected bool IsObstacle(Collider other) => Cast.IsObstacle(other);

        /// <summary>point の真下（少し上から探す）の地面の高さ。なければ false</summary>
        protected bool TryFindGround(Vector3 point, out float height) => Cast.TryFindGround(point, out height);

        protected static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
    }
}
