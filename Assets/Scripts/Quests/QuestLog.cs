using System;
using System.Collections.Generic;
using FrameBlast.Abilities;
using FrameBlast.Photography;
using FrameBlast.Residents;
using FrameBlast.Saving;
using UnityEngine;

namespace FrameBlast.Quests
{
    /// <summary>
    /// プレイヤーのクエスト帳。何が済んだかは、クリアしたダンジョンや持っている能力から毎回見直すので、
    /// 目的の途中を飛ばして進んでも止まらない（後ろの目的が済んでいれば、前の目的も済んだことにする）。
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PhotoAlbum))]
    public class QuestLog : MonoBehaviour
    {
        [SerializeField] QuestList list;
        [Tooltip("済んだかどうかを見直す間隔（秒）")]
        [SerializeField, Min(0.05f)] float checkInterval = 0.25f;

        readonly List<QuestRecord> records = new List<QuestRecord>();
        PhotoAlbum album;
        QuestRecord chosen;
        float nextCheck;
        bool hasTalked;
        /// <summary>始まったときの 1 回目は、前に済ませた分なので知らせない</summary>
        bool isQuiet = true;

        public IReadOnlyList<QuestRecord> Records => records;

        /// <summary>目印を出しているクエスト。選んでいなければ、今のメイン。どちらもなければ null</summary>
        public QuestRecord Tracked => chosen != null && chosen.IsActive
            ? chosen
            : records.Find(record => record.Data.Kind == QuestKind.Main && record.IsActive);

        /// <summary>始まったとき</summary>
        public event Action<QuestRecord> Started;
        /// <summary>目的が 1 つ済んで、次の目的になったとき</summary>
        public event Action<QuestRecord> Advanced;
        /// <summary>全部済んだとき</summary>
        public event Action<QuestRecord> Finished;
        /// <summary>セーブに残したいものが変わったとき</summary>
        public event Action Changed;

        void Awake()
        {
            album = GetComponent<PhotoAlbum>();
            foreach (QuestData quest in list.Quests) records.Add(new QuestRecord(quest));
        }

        void OnEnable()
        {
            Resident.Talked += OnTalked;
            Resident.Helped += OnHelped;
        }

        void OnDisable()
        {
            Resident.Talked -= OnTalked;
            Resident.Helped -= OnHelped;
        }

        void Update()
        {
            if (Time.time < nextCheck) return;
            nextCheck = Time.time + checkInterval;
            Check();
        }

        public QuestRecord Find(string id) => records.Find(record => record.Data.Id == id);

        /// <summary>目印を出すクエストにする。もう出しているものを選ぶと、メインに戻す</summary>
        public void Track(QuestRecord record)
        {
            chosen = record == Tracked || record.Data.Kind == QuestKind.Main ? null : record;
            Changed?.Invoke();
        }

        /// <summary>今のクエストの行き先。今のシーンになければ null</summary>
        public QuestPlace FindTarget()
        {
            QuestRecord tracked = Tracked;
            return tracked == null ? null : QuestPlace.Find(tracked.Current.Place);
        }

        /// <summary>セーブから戻す</summary>
        public void Restore(IEnumerable<QuestSave> saves, string tracked)
        {
            foreach (QuestSave save in saves)
            {
                QuestRecord record = Find(save.id);
                if (record == null) continue;
                record.IsStarted = true;
                record.Step = save.step;
            }
            chosen = Find(tracked);
        }

        public List<QuestSave> Capture()
        {
            List<QuestSave> saves = new List<QuestSave>();
            foreach (QuestRecord record in records)
                if (record.IsStarted) saves.Add(new QuestSave { id = record.Data.Id, step = record.Step });
            return saves;
        }

        /// <summary>セーブに残す、選んでいるクエスト。選んでいなければ空</summary>
        public string ChosenId => chosen != null && chosen.IsActive ? chosen.Data.Id : "";

        void Check()
        {
            if (isQuiet)
            {
                FindHelped();
                FindPassed();
            }
            bool previousDone = true;
            foreach (QuestRecord record in records)
            {
                bool isMain = record.Data.Kind == QuestKind.Main;
                if (isMain && previousDone) Begin(record);
                if (record.IsActive) CheckSteps(record);
                if (isMain) previousDone = record.IsFinished;
            }
            isQuiet = false;
        }

        void CheckSteps(QuestRecord record)
        {
            int step = record.Step;
            for (int i = record.Data.Steps.Count - 1; i >= record.Step; i--)
            {
                if (!IsDone(record, record.Data.Steps[i])) continue;
                step = i + 1;
                break;
            }
            // 頼まれた写真を手放したら、撮るところに戻す
            if (record.Current.Goal == QuestGoal.GivePhoto && !HasPhotoFor(record)) step = Mathf.Max(0, record.Step - 1);
            SetStep(record, step);
        }

        bool IsDone(QuestRecord record, QuestStep step)
        {
            GameSaver saver = GameSaver.Current;
            switch (step.Goal)
            {
                case QuestGoal.Reach:
                    QuestPlace place = QuestPlace.Find(step.Place);
                    return place != null && place.Contains(transform.position);
                case QuestGoal.Talk:
                    // クエスト帳がなかったころのセーブで先に進んでいれば、もう話したことにする
                    return hasTalked || (saver != null && saver.HasClearedAny);
                case QuestGoal.Ability: return PlayerAbilities.Current != null && PlayerAbilities.Current.Has(step.Ability);
                case QuestGoal.ClearDungeon: return saver != null && saver.HasCleared(step.Key);
                case QuestGoal.Hear:
                case QuestGoal.SeeMovie: return saver != null && saver.HasSeen(step.Key);
                case QuestGoal.TakePhoto: return HasPhotoFor(record);
                default: return false; // 渡したことは、OnHelped で知る
            }
        }

        bool HasPhotoFor(QuestRecord record)
        {
            foreach (Photo photo in album.Photos)
                if (record.Data.Giver.Wish.Matches(photo)) return true;
            return false;
        }

        void SetStep(QuestRecord record, int step)
        {
            if (step == record.Step) return;
            record.Step = step;
            Changed?.Invoke();
            if (isQuiet) return;
            if (record.IsFinished) Finished?.Invoke(record);
            else Advanced?.Invoke(record);
        }

        void Begin(QuestRecord record)
        {
            if (record.IsStarted) return;
            record.IsStarted = true;
            Changed?.Invoke();
            if (!isQuiet) Started?.Invoke(record);
        }

        QuestRecord FindRequest(Resident resident) => records.Find(record => record.Data.Giver == resident.Data);

        void OnTalked(Resident resident)
        {
            hasTalked = true;
            QuestRecord record = FindRequest(resident);
            if (record != null && resident.IsWaiting) Begin(record);
        }

        void OnHelped(Resident resident)
        {
            QuestRecord record = FindRequest(resident);
            if (record == null) return;
            Begin(record);
            SetStep(record, record.Data.Steps.Count);
        }

        /// <summary>
        /// 後ろのメインが始まっているか、もう進んでいれば、前のメインは済んだことにする。
        /// クエスト帳がなかったころや、目的を足す前のセーブで、前のメインに戻らないようにする
        /// </summary>
        void FindPassed()
        {
            bool isPassed = false;
            for (int i = records.Count - 1; i >= 0; i--)
            {
                QuestRecord record = records[i];
                if (record.Data.Kind != QuestKind.Main) continue;
                if (isPassed)
                {
                    Begin(record);
                    SetStep(record, record.Data.Steps.Count);
                }
                else isPassed = record.IsStarted || HasProgress(record);
            }
        }

        bool HasProgress(QuestRecord record)
        {
            foreach (QuestStep step in record.Data.Steps)
                if ((step.Goal == QuestGoal.Ability || step.Goal == QuestGoal.ClearDungeon) && IsDone(record, step)) return true;
            return false;
        }

        /// <summary>クエスト帳がなかったころのセーブで、もう済ませた頼みごとを入れる</summary>
        void FindHelped()
        {
            foreach (Facilities.Facility facility in Facilities.Facility.Active)
                if (facility is Resident resident && resident.IsDone) OnHelped(resident);
        }
    }
}
