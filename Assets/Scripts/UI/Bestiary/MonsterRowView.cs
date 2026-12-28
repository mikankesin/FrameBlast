using System;
using FrameBlast.Bestiary;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>図鑑の一覧の 1 行。モンスターの名前と、そろった条件の数を出す</summary>
    [RequireComponent(typeof(MenuButtonView), typeof(FocusNotifier), typeof(LayoutElement))]
    public class MonsterRowView : MonoBehaviour
    {
        const string UnknownName = "？？？";

        [SerializeField] TMP_Text label;
        [Tooltip("今使っているスキルのモンスターに出す印")]
        [SerializeField] GameObject equippedMark;
        [Tooltip("条件の数の大きさ（名前に比べた割合）")]
        [SerializeField, Range(0.3f, 1f)] float progressScale = 0.8f;
        [Tooltip("条件の数をそろえる位置（文字の左端から）")]
        [SerializeField, Min(0f)] float progressOffset = 250f;

        MenuButtonView button;

        public MonsterRecord Record { get; private set; }

        /// <summary>これを選んでいる状態になったとき</summary>
        public event Action<MonsterRowView> Focused;
        /// <summary>これに決めたとき</summary>
        public event Action<MonsterRowView> Chosen;

        void Awake()
        {
            button = GetComponent<MenuButtonView>();
            button.Clicked += () => Chosen?.Invoke(this);
            GetComponent<FocusNotifier>().Focused += () => Focused?.Invoke(this);
        }

        public void Show(MonsterRecord record, bool equipped)
        {
            Record = record;
            string name = record.IsKnown ? record.Page.Monster.DisplayName : UnknownName;
            string progress = record.IsComplete ? "完成" : record.IsKnown ? BookLabels.Progress(record) : "";
            label.text = $"{name}<pos={progressOffset:0}><size={progressScale * 100f:0}%>{progress}</size>";
            equippedMark.SetActive(equipped);
        }

        public void Select() => button.Select();
    }
}
