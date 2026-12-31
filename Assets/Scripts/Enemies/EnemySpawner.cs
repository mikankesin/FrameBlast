using System.Collections;
using System.Collections.Generic;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Enemies
{
    /// <summary>
    /// 敵の群れを置く場所。count 体を周りに出し、倒されたら、しばらくしてから出し直す。プレイヤーの目の前には出さない。
    /// activeDistance を決めると、近づいたときにだけ出し、遠く離れたら片づける（広いマップを軽くするため）。
    /// </summary>
    public class EnemySpawner : MonoBehaviour
    {
        /// <summary>プレイヤーとの距離を調べる間隔（秒）</summary>
        const float CheckInterval = 0.5f;
        /// <summary>activeDistance より、これだけ余分に離れたら片づける（境目で出たり消えたりしないように）（m）</summary>
        const float LeaveMargin = 40f;

        [SerializeField] EnemyBrain enemyPrefab;
        [Tooltip("同時にいる数")]
        [SerializeField, Min(1)] int count = 3;
        [Tooltip("出す範囲（m）")]
        [SerializeField, Min(0f)] float radius = 5f;
        [Tooltip("倒されてから、次を出すまでの時間（秒）")]
        [SerializeField, Min(0f)] float respawnDelay = 30f;
        [Tooltip("プレイヤーがこの距離より近い間は、出さずに待つ（m）")]
        [SerializeField, Min(0f)] float minPlayerDistance = 15f;
        [Tooltip("プレイヤーがこの距離まで近づいたら出し、離れたら片づける（m）。0 なら、始めから出したままにする")]
        [SerializeField, Min(0f)] float activeDistance;
        [Tooltip("地面として扱うレイヤー")]
        [SerializeField] LayerMask groundMask = ~0;

        readonly List<EnemyBrain> enemies = new List<EnemyBrain>();
        /// <summary>倒されて、次が出るのを待っている数</summary>
        int waiting;
        bool isOut;
        float nextCheck;

        void Start()
        {
            // 離れた群れが、同じ瞬間に一斉に調べないようにずらす
            nextCheck = Time.time + Random.Range(0f, CheckInterval);
            if (IsPlayerWithin(activeDistance, true)) BringOut();
        }

        void Update()
        {
            if (activeDistance <= 0f || Time.time < nextCheck) return;
            nextCheck = Time.time + CheckInterval;
            if (!isOut && IsPlayerWithin(activeDistance, false)) BringOut();
            else if (isOut && !IsPlayerWithin(activeDistance + LeaveMargin, true) && !enemies.Exists(e => e.IsFighting)) PutAway();
        }

        void BringOut()
        {
            isOut = true;
            for (int i = 0; i < count - waiting; i++) Spawn(i * 360f / count);
        }

        void PutAway()
        {
            isOut = false;
            foreach (EnemyBrain enemy in enemies)
            {
                enemy.Removed -= OnRemoved;
                Destroy(enemy.gameObject);
            }
            enemies.Clear();
        }

        /// <summary>もう出さないようにする。戦っている間と、プレイヤーが distance より近い間は、目の前で消えないように何もしない。片づけたら true</summary>
        public bool TryRetire(float distance)
        {
            if (enemies.Exists(e => e.IsFighting) || IsPlayerWithin(distance, true)) return false;
            PutAway();
            gameObject.SetActive(false);
            return true;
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
            enemies.Add(enemy);
        }

        void OnRemoved(EnemyBrain enemy)
        {
            enemy.Removed -= OnRemoved;
            enemies.Remove(enemy);
            if (isActiveAndEnabled) StartCoroutine(Respawn());
        }

        IEnumerator Respawn()
        {
            waiting++;
            yield return new WaitForSeconds(respawnDelay);
            while (IsPlayerWithin(minPlayerDistance, false)) yield return new WaitForSeconds(1f);
            waiting--;
            // 片づけてある間は、次に近づいたときにまとめて出す
            if (isOut) Spawn(Random.Range(0f, 360f));
        }

        /// <summary>プレイヤーが distance より近くにいるか。distance が 0 か、プレイヤーがいなければ whenUnknown</summary>
        bool IsPlayerWithin(float distance, bool whenUnknown)
        {
            PlayerHitReceiver player = PlayerHitReceiver.Current;
            if (player == null || distance <= 0f) return whenUnknown;
            return (player.transform.position - transform.position).sqrMagnitude < distance * distance;
        }

        void OnDrawGizmos()
        {
            Gizmos.color = new Color(1f, 0.3f, 0.3f, 0.8f);
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }
}
