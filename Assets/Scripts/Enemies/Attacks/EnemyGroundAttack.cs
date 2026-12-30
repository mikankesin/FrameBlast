using System.Collections.Generic;
using FrameBlast.Combat;
using FrameBlast.Effects;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Enemies
{
    /// <summary>
    /// 地面に予告を出してから当てる攻撃の土台。予告の色と、当たったところのエフェクトは、属性で決まる。
    /// 途中でやめると、自分に付いている予告は消える。
    /// </summary>
    public abstract class EnemyGroundAttack : EnemyAttack
    {
        /// <summary>属性のない攻撃の、予告の色</summary>
        static readonly Color plainWarning = new Color(1f, 0.3f, 0.12f);
        const float WarningBrightness = 1.3f;
        /// <summary>予告の上にいても、これより高い所にいれば当たらない（m）</summary>
        const float HitHeight = 1.7f;

        [Header("予告")]
        [Tooltip("地面に出す予告")]
        [SerializeField] GroundMarker marker;
        [Tooltip("攻撃の属性。体に属性をまとっている間は、その属性になる")]
        [SerializeField] Element element = Element.None;

        [Header("エフェクト")]
        [Tooltip("当たったところに出す、属性ごとのエフェクト")]
        [SerializeField] ImpactEffectSet burstEffects;
        [SerializeField, Min(0f)] float burstScale = 1f;

        readonly List<GroundMarker> shown = new List<GroundMarker>();
        ElementStatus status;

        /// <summary>今の攻撃の属性</summary>
        protected Element Element => status != null && status.InnateElement != Element.None ? status.InnateElement : element;
        protected Color WarningColor => WarningFor(Element);
        protected GroundMarker Marker => marker;

        protected virtual void Awake() => status = GetComponent<ElementStatus>();

        public static Color WarningFor(Element element) => (element == Element.None ? plainWarning : ElementColors.For(element)) * WarningBrightness;

        protected override void OnBegin() => shown.Clear();

        protected override void OnCancel()
        {
            foreach (GroundMarker warning in shown) if (warning != null) warning.Stop();
            shown.Clear();
        }

        /// <summary>予告を 1 つ出す。形は、返したものの ShowSector・ShowRect で決める</summary>
        protected GroundMarker AddMarker()
        {
            GroundMarker warning = Instantiate(marker);
            shown.Add(warning);
            return warning;
        }

        protected Hit CreateHit(Vector3 direction) => new Hit(damage, Element, 1f, direction, gameObject);

        /// <summary>point で、属性のエフェクトを大きく出す</summary>
        protected void Burst(Vector3 point, float scale = 1f)
        {
            if (burstEffects != null) burstEffects.PlayBurst(Element, point, burstScale * scale);
        }

        /// <summary>center から radius の中（高さも近いところ）に、target が立っているか</summary>
        public static bool IsStandingIn(PlayerHitReceiver target, Vector3 center, float radius)
        {
            if (target == null) return false;
            Vector3 to = target.transform.position - center;
            if (Mathf.Abs(to.y) > HitHeight) return false;
            to.y = 0f;
            return to.sqrMagnitude <= radius * radius;
        }

        /// <summary>point の下の地面。なければ point のまま</summary>
        protected static Vector3 OnGround(Vector3 point)
        {
            return GroundProbe.TryFind(point + Vector3.up * 1.6f, 6f, out RaycastHit ground) ? ground.point : point;
        }

        protected static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
    }
}
