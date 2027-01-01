using System.Collections.Generic;
using FrameBlast.Bestiary;
using FrameBlast.Quests;
using FrameBlast.Story;
using FrameBlast.Travel;
using TMPro;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>
    /// 新しく記録が増えたことを、画面の上のほうに短く知らせる（地図の目印・モンスター図鑑・クエスト・思い出など）。
    /// 続けて増えたときは、順番に 1 つずつ出す。
    /// </summary>
    public class RecordNoticeView : MonoBehaviour
    {
        [SerializeField] TravelLog travel;
        [SerializeField] MonsterLog book;
        [SerializeField] QuestLog quests;

        [Header("表示")]
        [SerializeField] CanvasGroup group;
        [Tooltip("何に加わったか（小さい字）")]
        [SerializeField] TMP_Text headingLabel;
        [SerializeField] TMP_Text titleLabel;
        [Tooltip("1 つを出しておく時間（秒）")]
        [SerializeField, Min(0.1f)] float showTime = 2.6f;
        [Tooltip("出る・消えるのにかかる時間（秒）")]
        [SerializeField, Min(0.01f)] float fadeTime = 0.25f;

        readonly Queue<(string heading, string title)> waiting = new Queue<(string, string)>();
        float timeLeft;

        void Awake()
        {
            group.alpha = 0f;
        }

        void OnEnable()
        {
            travel.Found += OnFound;
            book.Met += OnMet;
            book.Filled += OnFilled;
            book.Completed += OnCompleted;
            quests.Started += OnQuestStarted;
            quests.Finished += OnQuestFinished;
        }

        void OnDisable()
        {
            travel.Found -= OnFound;
            book.Met -= OnMet;
            book.Filled -= OnFilled;
            book.Completed -= OnCompleted;
            quests.Started -= OnQuestStarted;
            quests.Finished -= OnQuestFinished;
        }

        /// <summary>知らせを 1 つ加える</summary>
        public void Show(string heading, string title) => waiting.Enqueue((heading, title));

        void OnFound(TravelPoint point) => waiting.Enqueue(("地図から移動できるようになった", point.DisplayName));

        void OnMet(MonsterRecord record) => waiting.Enqueue(("図鑑に載った", record.Page.Monster.DisplayName));

        void OnFilled(MonsterRecord record, int goal) =>
            waiting.Enqueue(($"図鑑　{record.Page.Monster.DisplayName}　{BookLabels.Progress(record)}", BookLabels.GoalName(record.Page.Goals[goal])));

        void OnCompleted(MonsterRecord record) => waiting.Enqueue(("図鑑がそろって、技が強くなった", record.Page.Monster.DisplayName));

        void OnQuestStarted(QuestRecord record) => waiting.Enqueue(("新しいクエスト", record.Data.Title));

        void OnQuestFinished(QuestRecord record) => waiting.Enqueue(("クエストを達成した", record.Data.Title));

        void Update()
        {
            // 物語の場面の間は画面に出ないので、終わるまで待つ
            if (Cutscene.InProgress) return;
            timeLeft -= Time.deltaTime;
            if (timeLeft <= 0f && group.alpha <= 0f && waiting.Count > 0)
            {
                (headingLabel.text, titleLabel.text) = waiting.Dequeue();
                timeLeft = showTime;
            }
            group.alpha = Mathf.MoveTowards(group.alpha, timeLeft > 0f ? 1f : 0f, Time.deltaTime / fadeTime);
        }
    }
}
