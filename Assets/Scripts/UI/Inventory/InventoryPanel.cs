using System.Collections.Generic;
using System.Linq;
using FrameBlast.Equipment;
using FrameBlast.Items;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>
    /// 持ち物画面の中身。素材・カメラの部品・フレームを種類ごとに並べ、選んだものの説明を右に出す。
    /// カメラの部品は、ここで付け替えと強化ができる。
    /// </summary>
    public class InventoryPanel : MonoBehaviour
    {
        [Header("参照")]
        [SerializeField] PlayerInventory inventory;
        [SerializeField] PlayerWallet wallet;
        [SerializeField] PlayerEquipment equipment;

        [Header("一覧")]
        [SerializeField] CategoryTabView[] tabs;
        [SerializeField] InventoryCellView cellPrefab;
        [SerializeField] RectTransform cellContainer;
        [Tooltip("その種類を 1 つも持っていないときに出すもの")]
        [SerializeField] TMP_Text emptyLabel;

        [Header("説明")]
        [SerializeField] ItemDetailView detail;
        [Tooltip("できたとき・できないことを押したときの説明")]
        [SerializeField] TMP_Text messageLabel;

        readonly List<InventoryCellView> cells = new List<InventoryCellView>();
        readonly List<InventoryEntry> entries = new List<InventoryEntry>();
        InventoryCategory category;
        ItemData selected;

        void Awake()
        {
            foreach (CategoryTabView tab in tabs) tab.Clicked += SelectCategory;
            detail.EquipClicked += ToggleEquip;
            detail.UpgradeClicked += Upgrade;
        }

        void OnEnable()
        {
            messageLabel.text = "";
            Refresh();
            FocusSelected();
        }

        /// <summary>次に開いたとき、part を選んだ状態にする（装備画面の「強化」から来るとき）</summary>
        public void Select(CameraPartData part)
        {
            category = InventoryCategory.CameraPart;
            selected = part;
        }

        void SelectCategory(InventoryCategory next)
        {
            category = next;
            selected = null;
            messageLabel.text = "";
            Refresh();
        }

        void SelectCell(InventoryCellView cell)
        {
            selected = cell.Entry.Item;
            messageLabel.text = "";
            Refresh();
        }

        void ToggleEquip()
        {
            if (!TryGetSelectedPart(out OwnedPart part)) return;
            EquipResult result = equipment.SetPart(part.Data.Slot, equipment.IsEquipped(part) ? null : part);
            Finish(EquipmentLabels.Message(result));
        }

        void Upgrade()
        {
            if (!TryGetSelectedPart(out OwnedPart part)) return;
            EquipResult result = equipment.LevelUpPart(part);
            Finish(result == EquipResult.Ok
                ? $"<color=#F2D999>「{part.Data.DisplayName}」が Lv{part.Level} になりました</color>"
                : EquipmentLabels.Message(result));
        }

        /// <summary>操作の結果を画面に出す</summary>
        void Finish(string message)
        {
            messageLabel.text = message;
            Refresh();

            // 押したものが消えたり押せなくなったりしたら、ゲームパッドで続けられるように選び直す
            GameObject current = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
            bool lost = current == null || !current.activeInHierarchy;
            if (!lost && current.TryGetComponent(out Selectable selectable)) lost = !selectable.IsInteractable();
            if (lost) FocusSelected();
        }

        bool TryGetSelectedPart(out OwnedPart part)
        {
            part = equipment.OwnedParts.FirstOrDefault(p => p.Data == selected);
            return part != null;
        }

        void FocusSelected()
        {
            if (EventSystem.current == null) return;
            int index = SelectedIndex();
            GameObject target = index >= 0 ? cells[index].SelectObject : tabs[(int)category].gameObject;
            EventSystem.current.SetSelectedGameObject(target);
        }

        int SelectedIndex() => entries.FindIndex(e => e.Item == selected);

        void Refresh()
        {
            CollectEntries();
            // 選んでいたものがなくなったら、先頭を選ぶ
            if (SelectedIndex() < 0) selected = entries.Count > 0 ? entries[0].Item : null;

            foreach (CategoryTabView tab in tabs) tab.SetSelected(category);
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
                if (used) cells[i].Bind(entries[i], entries[i].Item == selected);
            }

            emptyLabel.gameObject.SetActive(entries.Count == 0);
            emptyLabel.text = EmptyText(category);

            int index = SelectedIndex();
            if (index >= 0) detail.Show(entries[index], inventory, wallet, equipment);
            else detail.Clear();
        }

        void CollectEntries()
        {
            entries.Clear();
            switch (category)
            {
                case InventoryCategory.Material:
                    foreach (MaterialItemData material in inventory.Materials.OrderByDescending(m => m.Rarity).ThenBy(m => m.Id))
                        entries.Add(new InventoryEntry(material, inventory.CountOf(material).ToString()));
                    break;
                case InventoryCategory.CameraPart:
                    foreach (OwnedPart part in equipment.OwnedParts.OrderBy(p => p.Data.Slot))
                        entries.Add(new InventoryEntry(part.Data, $"Lv{part.Level}", equipment.IsEquipped(part), part));
                    break;
                case InventoryCategory.Frame:
                    foreach (IGrouping<FrameData, FrameData> group in equipment.OwnedFrames.GroupBy(f => f).OrderByDescending(g => g.Key.Rate))
                        entries.Add(new InventoryEntry(group.Key, group.Count().ToString(), equipment.FreeCount(group.Key) < group.Count()));
                    break;
            }
        }

        static string EmptyText(InventoryCategory category)
        {
            switch (category)
            {
                case InventoryCategory.Material: return "素材がありません。地面で光っているものを拾うか、写真に収めると手に入ります";
                case InventoryCategory.CameraPart: return "カメラの部品がありません";
                default: return "フレームがありません";
            }
        }
    }
}
