using UnityEngine;
using FrameBlast.Bestiary;
using FrameBlast.Player;

namespace FrameBlast.Gimmicks
{
    /// <summary>
    /// 1 種類のモンスターで、図鑑の条件に合う写真を決まった数だけ撮ると入るスイッチ。どのモンスターでもよい。
    /// 図鑑がもう埋まっていても、ここで撮り直せば入る。
    /// </summary>
    public class BookSwitch : GimmickSwitch
    {
        [Header("図鑑の条件に合う写真を撮ると入る")]
        [Tooltip("必要な条件の数")]
        [SerializeField, Min(1)] int goalCount = 3;
        [Tooltip("プレイヤーがこの距離より近いときに撮った分だけ数える（m）")]
        [SerializeField, Min(1f)] float range = 20f;

        readonly GoalTally tally = new GoalTally();
        MonsterLog log;

        void OnDisable()
        {
            if (log != null) log.Shot -= OnShot;
            log = null;
        }

        protected override void Update()
        {
            base.Update();
            if (log != null || PlayerHitReceiver.Current == null) return;
            log = PlayerHitReceiver.Current.GetComponent<MonsterLog>();
            log.Shot += OnShot;
        }

        void OnShot(MonsterRecord record, int goal)
        {
            if (Vector3.Distance(log.transform.position, transform.position) > range) return;
            if (tally.Add(record, goal) >= goalCount) TurnOn();
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, range);
        }
    }
}
