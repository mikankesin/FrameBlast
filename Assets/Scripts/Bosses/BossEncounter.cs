using System;
using FrameBlast.Combat;
using FrameBlast.Enemies;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Bosses
{
    /// <summary>
    /// ボス戦の流れ。このオブジェクトの範囲に入ると、入口が閉まってボスが目を覚ます。
    /// ボスを倒すと、出口が開く。プレイヤーが倒れたら、ボスは最初の状態に戻り、入口がまた開く。
    /// </summary>
    [RequireComponent(typeof(BoxCollider))]
    public class BossEncounter : MonoBehaviour
    {
        enum Progress { Waiting, Fighting, PlayerDown, Cleared }

        [Tooltip("画面の上に出す名前")]
        [SerializeField] string bossName = "ボス";
        [SerializeField] EnemyBrain bossPrefab;
        [Tooltip("ボスが眠っている場所と向き")]
        [SerializeField] Transform spawnPoint;
        [Tooltip("戦っていない間だけ入る。入口の扉につなぐ")]
        [SerializeField] BossSwitch entrance;
        [Tooltip("倒すと入る。出口の扉につなぐ")]
        [SerializeField] BossSwitch clear;

        Progress progress;
        EnemyBrain boss;

        /// <summary>戦いが始まったとき</summary>
        public static event Action<BossEncounter> Started;
        /// <summary>戦いが終わったとき（倒した・プレイヤーが倒れた）</summary>
        public static event Action<BossEncounter> Ended;

        public string BossName => bossName;
        public EnemyBrain Boss => boss;
        public bool IsFighting => progress == Progress.Fighting;
        public bool IsCleared => progress == Progress.Cleared;

        void Start()
        {
            Prepare();
        }

        void OnDestroy()
        {
            if (progress == Progress.Fighting) Ended?.Invoke(this);
        }

        /// <summary>眠っているボスを置いて、入口を開ける</summary>
        void Prepare()
        {
            if (boss != null) Destroy(boss.gameObject);
            boss = Instantiate(bossPrefab, spawnPoint.position, spawnPoint.rotation);
            SetAwake(false);
            progress = Progress.Waiting;
            entrance.Set(true);
        }

        /// <summary>眠っている間は、狙えず、攻撃も当たらない</summary>
        void SetAwake(bool awake)
        {
            boss.enabled = awake;
            boss.GetComponent<CombatTarget>().enabled = awake;
        }

        void OnTriggerEnter(Collider other)
        {
            if (progress != Progress.Waiting || PlayerDefeat.InProgress) return;
            if (!other.TryGetComponent(out PlayerHitReceiver _)) return;
            progress = Progress.Fighting;
            entrance.Set(false);
            SetAwake(true);
            Started?.Invoke(this);
        }

        void Update()
        {
            switch (progress)
            {
                case Progress.Fighting:
                    if (boss == null || boss.State == EnemyState.Dead) Finish(Progress.Cleared);
                    else if (PlayerDefeat.InProgress) Finish(Progress.PlayerDown);
                    break;
                case Progress.PlayerDown:
                    // 画面が暗い間に、プレイヤーは部屋の外へ戻っている
                    if (!PlayerDefeat.InProgress) Prepare();
                    break;
            }
        }

        void Finish(Progress result)
        {
            progress = result;
            Ended?.Invoke(this);
            if (result == Progress.Cleared) clear.Set(true);
        }

        void OnDrawGizmos()
        {
            BoxCollider box = GetComponent<BoxCollider>();
            Gizmos.color = new Color(1f, 0.3f, 0.2f, 0.7f);
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawWireCube(box.center, box.size);
        }
    }
}
