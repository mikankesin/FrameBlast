using System.Collections.Generic;
using FrameBlast.Items;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>
    /// お店と作業台の画面の中身。できること（TradeMode）をタブで切り替え、
    /// 並んだものから選ぶと、右の説明から実行できる。
    /// </summary>
    public class TradePanel : MonoBehaviour
    {
        [Header("入力")]
        [Tooltip("InputSystem_Actions の UI/PreviousPage")]
        [SerializeField] InputActionReference previousAction;
        [Tooltip("InputSystem_Actions の UI/NextPage")]
        [SerializeField] InputActionReference nextAction;

        [Header("見出し")]
        [SerializeField] TMP_Text titleLabel;
        [SerializeField] TradeTabView[] tabs;
        [SerializeField] TMP_Text noteLabel;

        [Header("一覧")]
        [SerializeField] InventoryCellView cellPrefab;
        [SerializeField] RectTransform cellContainer;
        [Tooltip("並べるものがないときに出すもの")]
        [SerializeField] TMP_Text emptyLabel;

        [SerializeField] TradeDetailView detail;
        [Tooltip("できたことの説明")]
        [SerializeField] TMP_Text messageLabel;
        [SerializeField] UiSoundSet sounds;

        readonly List<InventoryCellView> cells = new List<InventoryCellView>();
        readonly List<TradeEntry> entries = new List<TradeEntry>();
        IReadOnlyList<TradeMode> modes;
        PlayerItems items;
        int modeIndex;
        ItemData selected;

        void Awake()
        {
            for (int i = 0; i < tabs.Length; i++)
            {
                int index = i;
                tabs[i].Clicked += () => SwitchMode(index);
            }
            detail.Confirmed += Execute;
        }

        void OnEnable()
        {
            previousAction.action.Enable();
            nextAction.action.Enable();
            SelectMode(0);
        }

        /// <summary>次に開いたときに出すものを決める。開く前に呼ぶ</summary>
        public void Setup(string title, IReadOnlyList<TradeMode> newModes, PlayerItems playerItems)
        {
            titleLabel.text = title;
            modes = newModes;
            items = playerItems;
        }

        void Update()
        {
            if (previousAction.action.WasPressedThisFrame()) SwitchMode((modeIndex + modes.Count - 1) % modes.Count);
            else if (nextAction.action.WasPressedThisFrame()) SwitchMode((modeIndex + 1) % modes.Count);
        }

        /// <summary>開いている間にタブを替える</summary>
        void SwitchMode(int index)
        {
            if (index != modeIndex) sounds.Play(UiSound.Page);
            SelectMode(index);
        }

        void SelectMode(int index)
        {
            modeIndex = index;
            selected = null;
            messageLabel.text = "";
            noteLabel.text = modes[index].Note;
            for (int i = 0; i < tabs.Length; i++)
            {
                bool used = i < modes.Count;
                tabs[i].gameObject.SetActive(used);
                if (used) tabs[i].Show(modes[i].Title, i == index);
            }
            Refresh(true);
            FocusSelected();
        }

        void SelectCell(InventoryCellView cell)
        {
            selected = cell.Entry.Item;
            messageLabel.text = "";
            Refresh(true);
        }

        void Execute(int count)
        {
            int index = SelectedIndex();
            if (index < 0) return;
            string message = entries[index].Execute(count);
            messageLabel.text = message;
            sounds.Play(message.Length > 0 ? modes[modeIndex].DoneSound : UiSound.Error);
            Refresh(false);

            // 押したものが消えたり押せなくなったりしたら、ゲームパッドで続けられるように選び直す
            GameObject current = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
            bool lost = current == null || !current.activeInHierarchy;
            if (!lost && current.TryGetComponent(out Selectable selectable)) lost = !selectable.IsInteractable();
            if (lost) FocusSelected();
        }

        void FocusSelected()
        {
            if (EventSystem.current == null) return;
            int index = SelectedIndex();
            EventSystem.current.SetSelectedGameObject(index >= 0 ? cells[index].SelectObject : tabs[modeIndex].SelectObject);
        }

        int SelectedIndex() => entries.FindIndex(e => e.Item == selected);

        void Refresh(bool resetCount)
        {
            entries.Clear();
            modes[modeIndex].Collect(entries);
            // 選んでいたものがなくなったら、先頭を選ぶ
            if (SelectedIndex() < 0)
            {
                selected = entries.Count > 0 ? entries[0].Item : null;
                resetCount = true;
            }

            while (cells.Count < entries.Count)
            {
                InventoryCellView cell = Instantiate(cellPrefab, cellContainer);
                cell.Clicked += SelectCell;
                cells.Add(cell);
            }
            for (int i = 0; i < cells.Count; i++)
            {
                bool used = i < entries.Count;
                cells[i].gameObject.SetActive(used);
                if (!used) continue;
                TradeEntry entry = entries[i];
                cells[i].Bind(new InventoryEntry(entry.Item, entry.Caption, entry.Equipped), entry.Item == selected);
            }

            emptyLabel.gameObject.SetActive(entries.Count == 0);
            emptyLabel.text = modes[modeIndex].EmptyText;

            int index = SelectedIndex();
            if (index >= 0) detail.Show(entries[index], items, resetCount);
            else detail.Clear();
        }
    }
}
