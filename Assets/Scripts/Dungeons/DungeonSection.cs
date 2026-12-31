using System;
using FrameBlast.Gimmicks;
using UnityEngine;

namespace FrameBlast.Dungeons
{
    /// <summary>ダンジョンの区切り 1 つ分。start を通ると始まり、次の区切りの start に着くと終わる</summary>
    [Serializable]
    public class DungeonSection
    {
        [Tooltip("この区切りの始まり。続きは、ここから始まる")]
        [SerializeField] Checkpoint start;
        [Tooltip("この区切りで戦う敵。いなければ空")]
        [SerializeField] EnemyWaves enemies;
        [Tooltip("この区切りで入れるスイッチ")]
        [SerializeField] GimmickSwitch[] switches = new GimmickSwitch[0];
        [Tooltip("この区切りで動く扉や橋")]
        [SerializeField] GimmickReceiver[] receivers = new GimmickReceiver[0];

        public Checkpoint Start => start;

        /// <summary>この区切りの敵を、隠す・出す</summary>
        public void ShowEnemies(bool visible)
        {
            if (enemies != null) enemies.gameObject.SetActive(visible);
        }

        /// <summary>もう終わった区切りとして、敵をなくし、仕掛けを解いたあとの状態にする</summary>
        public void Complete()
        {
            if (enemies != null) enemies.Clear();
            foreach (GimmickSwitch one in switches) one.RestoreOn();
            foreach (GimmickReceiver one in receivers) one.Restore(true);
        }
    }
}
