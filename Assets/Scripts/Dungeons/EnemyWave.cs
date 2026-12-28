using System;
using FrameBlast.Enemies;
using UnityEngine;

namespace FrameBlast.Dungeons
{
    /// <summary>一度に出てくる敵の組</summary>
    [Serializable]
    public class EnemyWave
    {
        [SerializeField] EnemyBrain[] enemies = new EnemyBrain[0];

        public EnemyBrain[] Enemies => enemies;

        /// <summary>全部倒したか</summary>
        public bool IsGone => Array.TrueForAll(enemies, enemy => enemy == null || enemy.State == EnemyState.Dead);
    }
}
