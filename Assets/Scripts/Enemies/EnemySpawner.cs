using System.Collections;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Enemies
{
    /// <summary>
    /// 敵の群れを置く場所。始まったときに count 体を周りに出し、倒されたら、しばらくしてから出し直す。
    /// プレイヤーの目の前には出さない。
    /// </summary>
    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField] EnemyBrain enemyPrefab;
        [Tooltip("同時にいる数")]
        [SerializeField, Min(1)] int count = 3;
        [Tooltip("出す範囲（m）")]
        [SerializeField, Min(0f)] float radius = 5f;
        [Tooltip("倒されてから、次を出すまでの時間（秒）")]
        [SerializeField, Min(0f)] float respawnDelay = 30f;
        [Tooltip("プレイヤーがこの距離より近い間は、出さずに待つ（m）")]
        [SerializeField, Min(0f)] float minPlayerDistance = 15f;
        [Tooltip("地面として扱うレイヤー")]
        [SerializeField] LayerMask groundMask = ~0;

        void Start()
        {
            for (int i = 0; i < count; i++) Spawn(i * 360f / count);
        }

        void Spawn(float angle)
        {
            float distance = count > 1 ? radius * Random.Range(0.4f, 1f) : 0f;
            Vector3 point = transform.position + Quaternion.Euler(0f, angle, 0f) * Vector3.forward * distance;
            if (Physics.Raycast(point + Vector3.up * 10f, Vector3.down, out RaycastHit ground, 30f, groundMask, QueryTriggerInteraction.Ignore))
                point = ground.point;

            EnemyBrain enemy = Instantiate(enemyPrefab, point, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f), transform);
            enemy.name = enemyPrefab.name;
            enemy.SetHome(transform.position);
            enemy.Removed += OnRemoved;
        }

        void OnRemoved(EnemyBrain enemy)
        {
            enemy.Removed -= OnRemoved;
            if (isActiveAndEnabled) StartCoroutine(Respawn());
        }

        IEnumerator Respawn()
        {
            yield return new WaitForSeconds(respawnDelay);
            while (IsPlayerNear()) yield return new WaitForSeconds(1f);
            Spawn(Random.Range(0f, 360f));
        }

        bool IsPlayerNear()
        {
            PlayerHitReceiver player = PlayerHitReceiver.Current;
            return player != null && Vector3.Distance(player.transform.position, transform.position) < minPlayerDistance;
        }

        void OnDrawGizmos()
        {
            Gizmos.color = new Color(1f, 0.3f, 0.3f, 0.8f);
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }
}
