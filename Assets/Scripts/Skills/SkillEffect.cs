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
        static readonly int ColorId = Shader.PropertyToID("_Color");
        static readonly Collider[] overlaps = new Collider[64];
        static readonly RaycastHit[] groundHits = new RaycastHit[16];

        [Header("見た目")]
        [Tooltip("属性の色に染めるもの")]
        [SerializeField] Renderer[] tintRenderers = new Renderer[0];
        [Tooltip("色の明るさ")]
        [SerializeField, Min(0f)] float brightness = 2f;

        [Header("音")]
        [Tooltip("使ったときの音")]
        [SerializeField] SoundData castSound;

        MaterialPropertyBlock block;

        protected SkillCast Cast { get; private set; }

        /// <summary>出している間、次のスキルを使えなくするか</summary>
        public virtual bool IsBusy => false;

        public void Play(SkillCast cast)
        {
            Cast = cast;
            SetIntensity(1f);
            SoundPlayer.PlayAt(castSound, transform.position);
            OnPlay();
        }

        protected abstract void OnPlay();

        /// <summary>見た目の濃さを変える（0 で見えなくなる）</summary>
        protected void SetIntensity(float intensity)
        {
            block ??= new MaterialPropertyBlock();
            Color color = ElementColors.For(Cast.Element) * (brightness * intensity);
            color.a = intensity;
            foreach (Renderer r in tintRenderers)
            {
                if (r == null) continue;
                r.GetPropertyBlock(block);
                block.SetColor(ColorId, color);
                r.SetPropertyBlock(block);
            }
        }

        /// <summary>丸い範囲の中の敵に当てる。already に入っている敵には当てず、当てた敵を加える</summary>
        protected void HitInSphere(Vector3 center, float radius, HashSet<CombatTarget> already)
        {
            int count = Physics.OverlapSphereNonAlloc(center, radius, overlaps, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                CombatTarget target = overlaps[i].GetComponentInParent<CombatTarget>();
                if (target == null || !already.Add(target)) continue;
                Vector3 direction = target.AimPoint - center;
                target.ReceiveHit(Cast.CreateHit(direction.sqrMagnitude > 0.01f ? direction.normalized : Vector3.up));
            }
        }

        /// <summary>技をさえぎる物か（地面や壁。敵・プレイヤー・弾は通す）</summary>
        protected bool IsObstacle(Collider other)
        {
            return !other.transform.IsChildOf(Cast.Caster) && other.GetComponentInParent<IHittable>() == null;
        }

        /// <summary>point の真下（少し上から探す）の地面の高さ。なければ false</summary>
        protected bool TryFindGround(Vector3 point, out float height)
        {
            height = float.NegativeInfinity;
            int count = Physics.RaycastNonAlloc(point + Vector3.up * 2f, Vector3.down, groundHits, 6f, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
                if (IsObstacle(groundHits[i].collider)) height = Mathf.Max(height, groundHits[i].point.y);
            return !float.IsNegativeInfinity(height);
        }

        protected static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
    }
}
