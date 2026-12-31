using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FrameBlast.Quests;
using FrameBlast.Residents;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FrameBlast.UI
{
    /// <summary>
    /// クエストの一覧。左に「メイン」と「頼みごと」、右に、選んでいるクエストの目的が出る。
    /// 頼みごとに決めると、その行き先に目印が出る。もう一度決めると、メインに戻る。
    /// </summary>
    public class QuestMenu : GameMenu
    {
        const string EmptyTitle = "頼みごとはありません";
        const string EmptySummary = "村や町の人に話しかけると、写真を頼まれることがあります。";
        const string TrackedNote = "ここへの目印を出しています";
        const string TrackNote = "選ぶと、ここへの目印を出します";

        [Header("入力")]
        [Tooltip("InputSystem_Actions の UI/Quest（開く・閉じる）")]
        [SerializeField] InputActionReference questAction;

        [Header("一覧")]
        [SerializeField] QuestLog log;
        [SerializeField] QuestListView[] lists = new QuestListView[0];
        [SerializeField] TMP_Text countLabel;

        [Header("選んでいるクエスト")]
        [SerializeField] TMP_Text titleLabel;
        [SerializeField] TMP_Text summaryLabel;
        [Tooltip("目的を並べる台。何も選んでいないときは隠す")]
        [SerializeField] GameObject stepsBack;
        [Tooltip("目的の行。クエストの目的の数だけ使う")]
        [SerializeField] QuestStepView[] steps = new QuestStepView[0];
        [Tooltip("お礼（頼みごとだけ）")]
        [SerializeField] TMP_Text rewardLabel;
        [SerializeField] TMP_Text actionLabel;

        protected override void Awake()
        {
            base.Awake();
            foreach (QuestListView list in lists)
            {
                list.Focused += record => ShowDetail(list, record);
                list.Chosen += Choose;
            }
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            questAction.action.Enable();
        }

        void LateUpdate()
        {
            bool pressed = questAction.action.WasPressedThisFrame();
            if (!IsOpen)
            {
                if (pressed) TryOpen();
                return;
            }
            if (pressed || CancelPressed)
            {
                Close();
                return;
            }
            KeepPlayerStopped();
        }

        /// <summary>ほかのメニューを閉じたあとに開く（ポーズから）</summary>
        public void OpenAfterClose() => StartCoroutine(OpenNextFrame());

        IEnumerator OpenNextFrame()
        {
            yield return null;
            TryOpen();
        }

        void TryOpen()
        {
            if (CanOpen) Open();
        }

        void ShowDetail(QuestListView list, QuestRecord record)
        {
            List<QuestRecord> same = log.Records.Where(one => one.Data.Kind == list.Kind).ToList();
            string count = $"達成　{same.Count(one => one.IsFinished)} / {same.Count}";
            // 道ばたの謎は、ワールドにだけある
            countLabel.text = RoadPuzzle.Count > 0 ? $"道の謎　{RoadPuzzle.SolvedCount} / {RoadPuzzle.Count}　　{count}" : count;
            titleLabel.text = record != null ? record.Data.Title : EmptyTitle;
            summaryLabel.text = record != null ? record.Data.Summary : EmptySummary;
            stepsBack.SetActive(record != null);
            // 先の目的は、そこまで進むまで出さない。行より多いときは、今の目的が見えるように、古いものから隠す
            int shownCount = record != null ? Mathf.Min(record.Step + 1, record.Data.Steps.Count) : 0;
            int first = Mathf.Max(0, shownCount - steps.Length);
            for (int i = 0; i < steps.Length; i++)
            {
                int index = first + i;
                bool used = index < shownCount;
                steps[i].gameObject.SetActive(used);
                if (used) steps[i].Show(record.Data.Steps[index].Text, record.Data.Steps[index].Hint, index < record.Step);
            }
            rewardLabel.text = record != null && record.Data.Giver != null ? RewardOf(record.Data.Giver) : "";
            actionLabel.text = record == null || record.IsFinished ? "" : record == log.Tracked ? TrackedNote : TrackNote;
        }

        static string RewardOf(ResidentData giver)
        {
            string text = $"お礼　{giver.RewardMoney} コイン";
            foreach (ResidentReward reward in giver.Rewards) text += $"　{reward.Item.DisplayName} ×{reward.Count}";
            return text;
        }

        void Choose(QuestRecord record)
        {
            if (record.IsFinished)
            {
                sounds.Play(UiSound.Error);
                return;
            }
            log.Track(record);
            sounds.Play(UiSound.Equip);
            foreach (QuestListView list in lists)
            {
                if (!list.isActiveAndEnabled) continue;
                list.Refresh();
                ShowDetail(list, record);
            }
        }
    }
}
