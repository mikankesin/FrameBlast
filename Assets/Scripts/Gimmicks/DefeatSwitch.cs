using System;
using UnityEngine;
using FrameBlast.Enemies;

namespace FrameBlast.Gimmicks
{
    /// <summary>決まった敵を全部倒すと入るスイッチ</summary>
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
            return enemy == null || enemy.State == EnemyState.Dead;
        }
    }
}
