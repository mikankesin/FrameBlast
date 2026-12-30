using System;
using FrameBlast.Residents;
using UnityEngine;

namespace FrameBlast.Quests
{
    /// <summary>遺跡番（RuinKeeper）が立つ場所 1 つと、そこで話すこと</summary>
    [Serializable]
    public class KeeperStop
    {
        [Tooltip("ここの話を聞いたことをセーブに残す名前。クエストの「住人の話（key）を聞く」と合わせる。一度決めたら変えない")]
        [SerializeField] string id;
        [Tooltip("このクエストの")]
        [SerializeField] QuestData quest;
        [Tooltip("この番号の目的（0 から）まで進んだら、ここに来る")]
        [SerializeField, Min(0)] int step;
        [SerializeField] ResidentData talk;
        [Tooltip("立つ場所と向き")]
        [SerializeField] Transform spot;
        [Tooltip("プレイヤーを連れて歩く道。子を順に通って、最後に spot に着く。空なら、見ていない間に移る")]
        [SerializeField] Transform path;

        public string Id => id;
        public QuestData Quest => quest;
        public int Step => step;
        public ResidentData Talk => talk;
        public Transform Spot => spot;
        public Transform Path => path;
    }
}
