using System;
using UnityEngine;
using FrameBlast.Enemies;

namespace FrameBlast.Gimmicks
{
    /// <summary>決まった敵が全部いなくなると入るスイッチ。倒しても、捕まえてもよい</summary>
    public class DefeatSwitch : GimmickSwitch
    {
        [Header("敵を倒すと入る")]
        [SerializeField] EnemyBrain[] enemies = new EnemyBrain[0];

        protected override void Update()
        {
            base.Update();
            if (!IsOn && Array.TrueForAll(enemies, IsGone)) TurnOn();
        }

        static bool IsGone(EnemyBrain enemy)
        {
            return enemy == null || enemy.State == EnemyState.Dead || enemy.State == EnemyState.Captured;
        }
    }
}
