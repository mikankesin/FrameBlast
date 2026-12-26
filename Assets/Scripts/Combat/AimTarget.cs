using System.Collections.Generic;
using UnityEngine;

namespace FrameBlast.Combat
{
    /// <summary>
    /// 写真を撃つとき、狙える相手。敵（CombatTarget）と、マップの仕掛け（GimmickTarget）の土台。
    /// 狙いの補助・飛んでいる写真の道すじ・弾の追尾は、これを見る。
    /// </summary>
    public abstract class AimTarget : MonoBehaviour
    {
        static readonly List<AimTarget> targets = new List<AimTarget>();

        /// <summary>今シーンにある、狙える相手の一覧</summary>
        public static IReadOnlyList<AimTarget> Targets => targets;

        [Tooltip("狙う中心。空なら、子の Renderer をまとめた範囲の中心")]
        [SerializeField] Transform aimPoint;

        Renderer[] renderers;

        /// <summary>今、狙えるか（倒れた敵や、もう動いた仕掛けは狙えない）</summary>
        public virtual bool CanBeAimed => isActiveAndEnabled;

        /// <summary>狙いの補助が届く角度の倍率。小さいほど、しっかり狙わないと選ばれない</summary>
        public virtual float AimAssistScale => 1f;

        /// <summary>狙う中心（ワールド座標）</summary>
        public Vector3 AimPoint
        {
            get
            {
                if (aimPoint != null) return aimPoint.position;
                Bounds bounds = GetBounds();
                return bounds.size == Vector3.zero ? transform.position : bounds.center;
            }
        }

        protected virtual void Awake()
        {
            renderers = GetComponentsInChildren<Renderer>();
        }

        protected virtual void OnEnable()
        {
            if (!targets.Contains(this)) targets.Add(this);
        }

        protected virtual void OnDisable()
        {
            targets.Remove(this);
        }

        /// <summary>見た目の範囲（ワールド空間）</summary>
        public Bounds GetBounds()
        {
            Bounds bounds = new Bounds(transform.position, Vector3.zero);
            bool found = false;
            foreach (Renderer r in renderers)
            {
                if (r == null || !r.enabled) continue;
                if (found) bounds.Encapsulate(r.bounds);
                else { bounds = r.bounds; found = true; }
            }
            return bounds;
        }
    }
}
