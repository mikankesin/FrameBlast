using FrameBlast.Enemies;
using FrameBlast.Saving;
using UnityEngine;

namespace FrameBlast.Guides
{
    /// <summary>
    /// 操作の案内（WayHints）で使う敵。村に着いて案内が終わったら、もう出さない。
    /// 遺跡番と歩くときに、また出てきて襲われないようにするため。
    /// </summary>
    [RequireComponent(typeof(EnemySpawner))]
    public class HintEnemies : MonoBehaviour
    {
        const float CheckInterval = 1f;

        [Tooltip("プレイヤーがこれより離れたら片づける（m）")]
        [SerializeField, Min(0f)] float retireDistance = 25f;

        EnemySpawner spawner;
        float nextCheck;

        void Awake()
        {
            spawner = GetComponent<EnemySpawner>();
            nextCheck = Time.time + CheckInterval;
        }

        void Update()
        {
            if (Time.time < nextCheck) return;
            nextCheck = Time.time + CheckInterval;
            if (GameSaver.Current != null && !GameSaver.Current.IsHinting) spawner.TryRetire(retireDistance);
        }
    }
}
