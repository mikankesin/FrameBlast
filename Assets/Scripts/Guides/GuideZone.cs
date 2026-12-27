using System.Collections.Generic;
using UnityEngine;
using FrameBlast.Gimmicks;

namespace FrameBlast.Guides
{
    /// <summary>
    /// 操作の案内を出す場所。プレイヤーがこの箱の中にいる間、lines を上から順に出す（GuideRunner）。
    /// 一度できた行は、もう出さない。
    /// </summary>
    public class GuideZone : MonoBehaviour
    {
        static readonly List<GuideZone> active = new List<GuideZone>();

        [Tooltip("箱の大きさ（m）。このオブジェクトが底の真ん中になる")]
        [SerializeField] Vector3 size = new Vector3(8f, 6f, 8f);
        [SerializeField] GuideLine[] lines = new GuideLine[0];
        [Tooltip("これが入ったら、残りの行があっても終わる（この部屋を抜ける扉のスイッチなど）。空なら使わない")]
        [SerializeField] GimmickSwitch endSwitch;

        int index;

        /// <summary>今シーンにある案内の場所</summary>
        public static IReadOnlyList<GuideZone> Active => active;

        /// <summary>今出す行。全部終わっていれば null</summary>
        public GuideLine Current => index < lines.Length && (endSwitch == null || !endSwitch.IsOn) ? lines[index] : null;

        void OnEnable() => active.Add(this);

        void OnDisable() => active.Remove(this);

        public bool Contains(Vector3 point)
        {
            Vector3 local = transform.InverseTransformPoint(point);
            return Mathf.Abs(local.x) <= size.x * 0.5f && Mathf.Abs(local.z) <= size.z * 0.5f && local.y >= -1f && local.y <= size.y;
        }

        /// <summary>今の行を終えて、次の行へ進む</summary>
        public void Advance() => index++;

        void OnDrawGizmos()
        {
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.color = new Color(0.4f, 0.8f, 1f, 0.8f);
            Gizmos.DrawWireCube(Vector3.up * size.y * 0.5f, size);
        }
    }
}
