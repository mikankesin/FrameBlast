using System.Collections.Generic;
using UnityEngine;

namespace FrameBlast.Audio
{
    /// <summary>
    /// この箱の中にプレイヤーがいる間は、フィールドの BGM の代わりに、この場所の曲を流す（村など）。
    /// 曲を替えるのは FieldMusic。戦っている間は、ここでも戦闘の曲になる。
    /// 倒れて戻るときのように、一瞬で場所が変わっても正しく分かるように、当たり判定ではなく位置で調べる。
    /// </summary>
    public class MusicArea : MonoBehaviour
    {
        static readonly List<MusicArea> active = new List<MusicArea>();

        [SerializeField] MusicData music;
        [SerializeField] Transform player;
        [Tooltip("箱の大きさ（m）。真ん中は、このオブジェクトの位置")]
        [SerializeField] Vector3 size = new Vector3(40f, 40f, 40f);

        /// <summary>施設の画面を開いている間の曲。null でなければ、場所の曲よりも先に使う</summary>
        public static MusicData FacilityMusic { get; set; }

        // エディターで、前に再生したときの状態が残らないようにする
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() => FacilityMusic = null;

        /// <summary>プレイヤーが今いる場所の曲。曲の決まった場所にいなければ null</summary>
        public static MusicData CurrentMusic
        {
            get
            {
                foreach (MusicArea area in active) if (area.HasPlayer) return area.music;
                return null;
            }
        }

        bool HasPlayer => player != null && new Bounds(Vector3.zero, size).Contains(transform.InverseTransformPoint(player.position));

        void OnEnable() => active.Add(this);

        void OnDisable() => active.Remove(this);

        void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.8f, 0.4f, 0.8f);
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawWireCube(Vector3.zero, size);
        }
    }
}
