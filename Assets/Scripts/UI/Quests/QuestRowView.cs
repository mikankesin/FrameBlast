using System;
using FrameBlast.Quests;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>クエストの一覧の 1 行。名前と、達成したかを出す</summary>
    [RequireComponent(typeof(MenuButtonView), typeof(FocusNotifier), typeof(LayoutElement))]
    public class QuestRowView : MonoBehaviour
    {
        [SerializeField] TMP_Text label;
        [Tooltip("目印を出しているクエストに出す印")]
        [SerializeField] GameObject trackedMark;
        [Tooltip("「達成」の大きさ（名前に比べた割合）")]
        [SerializeField, Range(0.3f, 1f)] float doneScale = 0.8f;
        [Tooltip("「達成」をそろえる位置（文字の左端から）")]
        [SerializeField, Min(0f)] float doneOffset = 350f;

        MenuButtonView button;

        public QuestRecord Record { get; private set; }

        /// <summary>これを選んでいる状態になったとき</summary>
        public event Action<QuestRowView> Focused;
        /// <summary>これに決めたとき</summary>
        public event Action<QuestRowView> Chosen;

        void Awake()
        {
            button = GetComponent<MenuButtonView>();
            button.Clicked += () => Chosen?.Invoke(this);
            GetComponent<FocusNotifier>().Focused += () => Focused?.Invoke(this);
        }

        public void Show(QuestRecord record, bool tracked)
        {
            Record = record;
            string done = record.IsFinished ? "達成" : "";
            label.text = $"{record.Data.Title}<pos={doneOffset:0}><size={doneScale * 100f:0}%>{done}</size>";
            trackedMark.SetActive(tracked);
        }

        public void Select() => button.Select();
    }
}
