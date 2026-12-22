using System.Collections.Generic;
using FrameBlast.Audio;
using FrameBlast.Combat;
using UnityEngine;

namespace FrameBlast.Skills
{
    /// <summary>
    /// スキルの技の土台。プレハブに付け、PlayerSkills が作って Play を呼ぶ。
    /// 動きと当たり判定は、これを継承して作る。見た目は属性の色に染まる。
    /// </summary>
    public abstract class SkillEffect : MonoBehaviour
    {
        static readonly Collider[] overlaps = new Collider[64];

        [Header("見た目")]
        [Tooltip("属性の色に染めるもの")]
        [SerializeField] Renderer[] tintRenderers = new Renderer[0];
        [Tooltip("色の明るさ")]
        [SerializeField, Min(0f)] float brightness = 2f;

        [Header("音")]
        [Tooltip("使ったときの音")]
        [SerializeField] SoundData castSound;

        protected SkillCast Cast { get; private set; }

        /// <summary>出している間、次のスキルを使えなくするか</summary>
        public virtual bool IsBusy => false;

        /// <summary>使ってから、技が続く時間（秒）。待ち時間は、これが過ぎてから数え始める</summary>
        public virtual float ActiveTime => 0f;

        /// <summary>続いている技を、途中で終わらせる（スキルが入れ替わったとき）</summary>
        public virtual void Dismiss() { }

        public void Play(SkillCast cast)
        {
            Cast = cast;
            SetIntensity(1f);
            SoundPlayer.PlayAt(castSound, transform.position);
            OnPlay();
        }

        protected abstract void OnPlay();

        /// <summary>見た目の濃さを変える（0 で見えなくなる）</summary>
        protected void SetIntensity(float intensity) => ElementTint.Apply(tintRenderers, Cast.Element, brightness, intensity);

        /// <summary>丸い範囲の中の敵に当てる。already に入っている敵には当てず、当てた敵を加える。scale は威力にかける割合</summary>
        protected void HitInSphere(Vector3 center, float radius, HashSet<CombatTarget> already, float scale = 1f)
        {
            int count = Physics.OverlapSphereNonAlloc(center, radius, overlaps, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                CombatTarget target = overlaps[i].GetComponentInParent<CombatTarget>();
                if (target == null || !already.Add(target)) continue;
                Vector3 direction = target.AimPoint - center;
                target.ReceiveHit(Cast.CreateHit(direction.sqrMagnitude > 0.01f ? direction.normalized : Vector3.up, scale));
            }
        }

        /// <summary>技をさえぎる物か（地面や壁。敵・プレイヤー・弾は通す）</summary>
        protected bool IsObstacle(Collider other) => Cast.IsObstacle(other);

        /// <summary>point の真下（少し上から探す）の地面の高さ。なければ false</summary>
        protected bool TryFindGround(Vector3 point, out float height) => Cast.TryFindGround(point, out height);

        protected static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
    }
}
