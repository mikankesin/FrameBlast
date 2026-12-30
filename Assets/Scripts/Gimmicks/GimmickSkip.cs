using FrameBlast.Player;
using FrameBlast.Quests;
using UnityEngine;

namespace FrameBlast.Gimmicks
{
    /// <summary>
    /// 道をふさぐ仕掛けを、クエストが先に進んでいれば、もう解いたことにする。
    /// あとから道に置いた仕掛けが、前からあるセーブで帰り道をふさがないようにする
    /// </summary>
    [RequireComponent(typeof(GimmickSwitch))]
    public class GimmickSkip : MonoBehaviour
    {
        [SerializeField] QuestData quest;
        [Tooltip("この番号の目的（0 から）まで進んでいたら、解いたことにする")]
        [SerializeField, Min(0)] int step = 1;
        [Tooltip("一緒に動かすもの（扉など）")]
        [SerializeField] GimmickReceiver[] receivers = new GimmickReceiver[0];

        const float Interval = 1f;

        GimmickSwitch gimmick;
        QuestLog log;
        float nextCheck;

        void Awake()
        {
            gimmick = GetComponent<GimmickSwitch>();
        }

        void Update()
        {
            if (Time.time < nextCheck) return;
            nextCheck = Time.time + Interval;
            if (log == null && (PlayerHitReceiver.Current == null || !PlayerHitReceiver.Current.TryGetComponent(out log))) return;

            QuestRecord record = log.Find(quest.Id);
            if (!gimmick.IsOn && (record == null || !record.IsStarted || record.Step < step)) return;
            if (!gimmick.IsOn)
            {
                gimmick.RestoreOn();
                foreach (GimmickReceiver receiver in receivers) receiver.Restore(true);
            }
            enabled = false;
        }
    }
}
