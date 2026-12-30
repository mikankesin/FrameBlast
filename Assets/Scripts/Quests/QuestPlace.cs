using System.Collections.Generic;
using UnityEngine;

namespace FrameBlast.Quests
{
    /// <summary>クエストの行き先。目印は、この場所の上に出る</summary>
    public class QuestPlace : MonoBehaviour
    {
        static readonly List<QuestPlace> active = new List<QuestPlace>();

        [Tooltip("クエスト（QuestStep の place）から呼ぶ名前")]
        [SerializeField] string id;
        [Tooltip("この距離に入ったら、着いたことにする（m）")]
        [SerializeField, Min(0.5f)] float radius = 20f;
        [Tooltip("目印を出す高さ（m）")]
        [SerializeField] float markHeight = 3f;

        public float MarkHeight => markHeight;

        /// <summary>id の行き先。今のシーンになければ null</summary>
        public static QuestPlace Find(string id) => string.IsNullOrEmpty(id) ? null : active.Find(place => place.id == id);

        void OnEnable() => active.Add(this);

        void OnDisable() => active.Remove(this);

        /// <summary>position が、着いたことになる近さか（高さのちがいは見ない）</summary>
        public bool Contains(Vector3 position)
        {
            Vector3 to = transform.position - position;
            to.y = 0f;
            return to.sqrMagnitude < radius * radius;
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.85f, 0.4f, 0.8f);
            Gizmos.DrawWireSphere(transform.position, radius);
            Gizmos.DrawLine(transform.position, transform.position + Vector3.up * markHeight);
        }
    }
}
