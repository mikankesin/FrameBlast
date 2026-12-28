using FrameBlast.Enemies;
using UnityEngine;

namespace FrameBlast.Gimmicks
{
    /// <summary>スイッチが入ったら、同じ場所の EnemySpawner を止める。今いる敵はそのまま残り、次からは出てこない</summary>
    [RequireComponent(typeof(EnemySpawner))]
    public class SpawnerStop : GimmickReceiver
    {
        protected override void Apply(bool active, bool instantly)
        {
            EnemySpawner spawner = GetComponent<EnemySpawner>();
            spawner.enabled = !active;
            // 倒されてから次を出すまで待っている分も、取りやめる
            if (active) spawner.StopAllCoroutines();
        }
    }
}
