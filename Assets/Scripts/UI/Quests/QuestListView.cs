using System;
using System.Collections.Generic;
using FrameBlast.Quests;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>クエストの画面の、1 種類分の一覧（メイン・頼みごと）。始まったものだけを並べる</summary>
    public class QuestListView : MonoBehaviour
    {
        [SerializeField] QuestKind kind;
        [SerializeField] QuestLog log;
        [SerializeField] QuestRowView rowPrefab;
        [Tooltip("まだ 1 つもないときに出すもの")]
        [SerializeField] GameObject emptyNote;

        readonly List<QuestRowView> rows = new List<QuestRowView>();
        bool waiting;

        /// <summary>行を選んでいる状態になったとき。1 つもなければ null を渡す</summary>
        public event Action<QuestRecord> Focused;
        /// <summary>行に決めたとき</summary>
        public event Action<QuestRecord> Chosen;

        public QuestKind Kind => kind;

        void OnEnable()
        {
            Refresh();
            waiting = true;
        }

        // 同じときに出てくる行の準備が終わってから選ぶ
        void Update()
        {
            if (!waiting) return;
            waiting = false;
            QuestRowView first = rows.Find(row => row.Record == log.Tracked)
                ?? rows.Find(row => row.Record.IsActive)
                ?? (rows.Count > 0 ? rows[rows.Count - 1] : null);
            Focused?.Invoke(first != null ? first.Record : null);
            if (first != null) first.Select();
        }

        /// <summary>始まったクエストに合わせて、行を足して書き直す</summary>
        public void Refresh()
        {
            foreach (QuestRecord record in log.Records)
            {
                if (record.Data.Kind != kind || !record.IsStarted) continue;
                QuestRowView row = rows.Find(one => one.Record == record);
                if (row == null) row = Add();
                row.Show(record, record == log.Tracked);
            }
            emptyNote.SetActive(rows.Count == 0);
        }

        QuestRowView Add()
        {
            QuestRowView row = Instantiate(rowPrefab, transform);
            row.Focused += focused => Focused?.Invoke(focused.Record);
            row.Chosen += chosen => Chosen?.Invoke(chosen.Record);
            rows.Add(row);
            return row;
        }
    }
}
