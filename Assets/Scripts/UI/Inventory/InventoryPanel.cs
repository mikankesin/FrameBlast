using System.Collections.Generic;
using System.Linq;
using FrameBlast.Combat;
using FrameBlast.Equipment;
using FrameBlast.Items;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>
    /// 持ち物画面の中身。素材・カメラの部品・フレーム・道具を種類ごとに並べ、選んだものの説明を右に出す。
    /// カメラの部品は付け替え、回復アイテムは使うことができる（強化は作業台でする）。
    /// </summary>
    public class InventoryPanel : MonoBehaviour
    {
        [Header("参照")]
        [SerializeField] PlayerInventory inventory;
        [SerializeField] PlayerWallet wallet;
        [SerializeField] PlayerEquipment equipment;
        [SerializeField] HealingItemUser healing;
        [SerializeField] Health health;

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
        [SerializeField] UiSoundSet sounds;

        readonly List<InventoryCellView> cells = new List<InventoryCellView>();
        readonly List<InventoryEntry> entries = new List<InventoryEntry>();
        InventoryCategory category;
        ItemData selected;

        void Awake()
        {
            foreach (CategoryTabView tab in tabs) tab.Clicked += SelectCategory;
            detail.EquipClicked += ToggleEquip;
            detail.UseClicked += UseSelected;
        }

        void OnEnable()
        {
            messageLabel.text = "";
            Refresh();
            FocusSelected();
        }

        /// <summary>次に開いたとき、part を選んだ状態にする（装備画面の「詳細」から来るとき）</summary>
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
            bool remove = equipment.IsEquipped(part);
            EquipResult result = equipment.SetPart(part.Data.Slot, remove ? null : part);
            sounds.Play(result != EquipResult.Ok ? UiSound.Error : remove ? UiSound.Unequip : UiSound.Equip);
            Finish(EquipmentLabels.Message(result));
        }

        void UseSelected()
        {
            // 音は PlayerItemSounds が鳴らす
            if (selected is HealingItemData item) Finish(EquipmentLabels.Message(healing.Use(item), item));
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
            if (index >= 0) detail.Show(entries[index], inventory, wallet, equipment, health);
            else detail.Clear();
        }

        void CollectEntries()
        {
            entries.Clear();
            switch (category)
            {
                case InventoryCategory.Material:
                    CollectStackables<MaterialItemData>();
                    break;
                case InventoryCategory.CameraPart:
                    foreach (OwnedPart part in equipment.OwnedParts.OrderBy(p => p.Data.Slot))
                        entries.Add(new InventoryEntry(part.Data, $"Lv{part.Level}", equipment.IsEquipped(part), part));
                    break;
                case InventoryCategory.Frame:
                    foreach (IGrouping<FrameData, FrameData> group in equipment.OwnedFrames.GroupBy(f => f).OrderByDescending(g => g.Key.Rate))
                        entries.Add(new InventoryEntry(group.Key, group.Count().ToString(), equipment.FreeCount(group.Key) < group.Count()));
                    break;
                case InventoryCategory.Tool:
                    CollectStackables<HealingItemData>();
                    CollectStackables<CaptureCameraData>();
                    break;
            }
        }

        void CollectStackables<T>() where T : StackableItemData
        {
            foreach (T item in inventory.Items.OfType<T>().OrderByDescending(i => i.Rarity).ThenBy(i => i.Id))
                entries.Add(new InventoryEntry(item, inventory.CountOf(item).ToString()));
        }

        static string EmptyText(InventoryCategory category)
        {
            switch (category)
            {
                case InventoryCategory.Material: return "素材がありません。地面で光っているものを拾うか、写真に収めると手に入ります";
                case InventoryCategory.CameraPart: return "カメラの部品がありません";
                case InventoryCategory.Tool: return "道具がありません。回復薬や使い捨てカメラは、村のお店で買うか、作業台で作れます";
                default: return "フレームがありません";
            }
        }
    }
}
