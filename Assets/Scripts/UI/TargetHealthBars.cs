using System.Collections.Generic;
using FrameBlast.Combat;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>敵の頭の上に体力バーを出す。体力が減っている敵か、状態が付いている敵にだけ出す</summary>
    public class TargetHealthBars : MonoBehaviour
    {
        [SerializeField] TargetHealthBar barPrefab;
        [Tooltip("空なら Camera.main")]
        [SerializeField] Camera viewCamera;
        [Tooltip("この距離より遠い敵には出さない（m）")]
        [SerializeField, Min(0f)] float maxDistance = 30f;
        [Tooltip("敵の頭からの高さ（m）")]
        [SerializeField] float headOffset = 0.1f;

        readonly List<TargetHealthBar> bars = new List<TargetHealthBar>();

        void LateUpdate()
        {
            Camera cam = viewCamera != null ? viewCamera : Camera.main;
            int used = 0;
            if (cam != null)
            {
                foreach (CombatTarget target in CombatTarget.Active)
                {
                    if (!ShouldShow(target)) continue;

                    Bounds bounds = target.GetBounds();
                    Vector3 point = new Vector3(bounds.center.x, bounds.max.y + headOffset, bounds.center.z);
                    Vector3 screen = cam.WorldToScreenPoint(point);
                    if (screen.z <= 0f || screen.z > maxDistance) continue;

                    if (used == bars.Count) bars.Add(Instantiate(barPrefab, transform));
                    bars[used].gameObject.SetActive(true);
                    bars[used].Show(target, screen);
                    used++;
                }
            }
            for (int i = used; i < bars.Count; i++) bars[i].gameObject.SetActive(false);
        }

        static bool ShouldShow(CombatTarget target)
        {
            if (target.Health.IsDead || target.HidesHeadBar || target.IsConcealed) return false;
            bool hasCondition = target.Status != null && target.Status.Conditions != ElementCondition.None;
            return hasCondition || target.Health.Ratio < 1f;
        }
    }
}
