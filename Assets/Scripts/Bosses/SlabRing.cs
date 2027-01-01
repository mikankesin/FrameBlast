using FrameBlast.Abilities;
using FrameBlast.Enemies;
using UnityEngine;

namespace FrameBlast.Bosses
{
    /// <summary>
    /// 【刻みの番人】後半に展開する、体のまわりを回る石の板。板のあるところに当たった攻撃は、弱点に届かない。
    /// 板のすき間をねらうか、撮って止めると板が下がって、どこからでも届く。倒れている間も下がる。
    /// 後半だけ使うので、始めは止めておき、BossPhases で動かす。
    /// </summary>
    [RequireComponent(typeof(EnemyBrain), typeof(EnemyPhotoStop))]
    public class SlabRing : MonoBehaviour
    {
        [Tooltip("板をまとめたもの。子が、板 1 枚ずつ。写真に写る大きさが変わらないように、体の子にはしない")]
        [SerializeField] Transform ringPrefab;
        [Tooltip("回る速さ（度/秒）")]
        [SerializeField] float spinSpeed = 55f;
        [Tooltip("板 1 枚が守る角度（度）")]
        [SerializeField, Range(1f, 180f)] float slabAngle = 42f;
        [Tooltip("下がっている間の、沈む深さ（m）")]
        [SerializeField, Min(0f)] float openDrop = 2.6f;
        [Tooltip("上がる・下がるのにかかる時間（秒）")]
        [SerializeField, Min(0.01f)] float moveTime = 0.45f;

        EnemyBrain brain;
        EnemyPhotoStop stop;
        Transform ring;
        float raised;

        /// <summary>板が上がっていて、攻撃をさえぎるか</summary>
        bool IsRaised => ring != null && !stop.IsActive && brain.State != EnemyState.Down && brain.State != EnemyState.Dead;

        void Awake()
        {
            brain = GetComponent<EnemyBrain>();
            stop = GetComponent<EnemyPhotoStop>();
        }

        void OnEnable()
        {
            raised = 0f;
            ring = Instantiate(ringPrefab, transform.position, transform.rotation);
            Place();
        }

        void OnDisable()
        {
            if (ring != null) Destroy(ring.gameObject);
        }

        /// <summary>direction の向きに飛んできた攻撃を、板がさえぎるか</summary>
        public bool Covers(Vector3 direction)
        {
            Vector3 from = new Vector3(-direction.x, 0f, -direction.z);
            if (!IsRaised || from.sqrMagnitude < 0.0001f) return false;
            foreach (Transform slab in ring)
            {
                Vector3 to = slab.position - ring.position;
                to.y = 0f;
                if (Vector3.Angle(from, to) <= slabAngle * 0.5f) return true;
            }
            return false;
        }

        void LateUpdate()
        {
            raised = Mathf.MoveTowards(raised, IsRaised ? 1f : 0f, Time.deltaTime / moveTime);
            if (!brain.IsStopped) ring.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.Self);
            Place();
        }

        void Place() => ring.position = transform.position + Vector3.down * (openDrop * (1f - Mathf.SmoothStep(0f, 1f, raised)));
    }
}
