using System;
using System.Collections.Generic;
using FrameBlast.Equipment;
using FrameBlast.Photography;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace FrameBlast.UI
{
    /// <summary>
    /// 装備画面の中身。写真の枠・手札・カメラの部品・今の能力を並べ、押されたら PlayerEquipment に伝える。
    /// 部品の「強化」を押すと、持ち物画面でその部品を開く。
    /// ボタンや写真にマウスを乗せる（ゲームパッドで選ぶ）と、付け替えた後の能力を試しに出す。
    /// </summary>
    public class EquipmentPanel : MonoBehaviour
    {
        [Header("参照")]
        [SerializeField] PlayerEquipment equipment;
        [SerializeField] PhotoAlbum album;
        [Tooltip("部品の強化をする、持ち物画面")]
        [SerializeField] InventoryPanel inventoryPanel;
        [SerializeField] MenuPages pages;

        [Header("写真")]
        [SerializeField] EquipPhotoSlotView[] photoSlots;
        [Tooltip("手札の写真 1 枚")]
        [SerializeField] EquipHandPhotoView handPhotoPrefab;
        [Tooltip("手札の写真を並べる場所")]
        [SerializeField] RectTransform handContainer;
        [Tooltip("手札が空のときに出すもの")]
        [SerializeField] GameObject emptyHand;

        [Header("カメラの部品")]
        [SerializeField] CameraPartRowView[] partRows;

        [Header("能力")]
        [SerializeField] StatRowView statRowPrefab;
        [SerializeField] RectTransform statContainer;

        [Tooltip("できないことを押したときの説明")]
        [SerializeField] TMP_Text messageLabel;

        readonly List<EquipHandPhotoView> handViews = new List<EquipHandPhotoView>();
        readonly List<StatRowView> statRows = new List<StatRowView>();
        int selectedSlot;
        Action<Loadout> preview;

        void Awake()
        {
            for (int i = 0; i < photoSlots.Length; i++)
            {
                int slot = i;
                EquipPhotoSlotView view = photoSlots[i];
                view.SelectClicked += () => SelectSlot(slot);
                view.FrameClicked += () =>
                {
                    equipment.SetFrame(slot, equipment.NextFrame(slot));
                    Finish(EquipResult.Ok);
                };
                view.RemoveClicked += () => Finish(equipment.UnequipPhoto(slot));
                view.FrameFocused += () => SetPreview(l => l.Frames[slot] = equipment.NextFrame(slot));
                view.RemoveFocused += () => SetPreview(l => l.Photos[slot] = null);
                view.Unfocused += () => SetPreview(null);
            }

            foreach (CameraPartRowView view in partRows)
            {
                CameraPartSlot slot = view.Slot;
                view.ChangeClicked += () => Finish(equipment.SetPart(slot, equipment.NextPart(slot)));
                view.LevelUpClicked += () => OpenUpgrade(slot);
                view.ChangeFocused += () => SetPreview(l => PreviewPart(l, slot));
                view.LevelUpFocused += () => SetPreview(l => PreviewLevelUp(l, slot));
                view.Unfocused += () => SetPreview(null);
            }
        }

        void OnEnable()
        {
            preview = null;
            messageLabel.text = "";
            selectedSlot = Mathf.Max(0, FirstEmptySlot());
            Refresh();
            FocusSelectedSlot();
        }

        void SelectSlot(int slot)
        {
            selectedSlot = slot;
            Finish(EquipResult.Ok);
        }

        void EquipFromHand(Photo photo)
        {
            EquipResult result = equipment.EquipPhoto(selectedSlot, photo);
            if (result == EquipResult.Ok)
            {
                // 続けて付けられるように、空いている枠へ進む
                int next = FirstEmptySlot();
                if (next >= 0) selectedSlot = next;
            }
            Finish(result);
        }

        void OpenUpgrade(CameraPartSlot slot)
        {
            inventoryPanel.Select(equipment.PartAt(slot).Data);
            pages.Open(inventoryPanel.gameObject);
        }

        /// <summary>操作の結果を画面に出す</summary>
        void Finish(EquipResult result)
        {
            messageLabel.text = EquipmentLabels.Message(result);
            Refresh();

            // 押したものが消えたり押せなくなったりしたら、ゲームパッドで続けられるように選び直す
            GameObject current = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
            if (current == null || !current.activeInHierarchy) FocusSelectedSlot();
        }

        void FocusSelectedSlot()
        {
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(photoSlots[selectedSlot].SelectObject);
        }

        int FirstEmptySlot()
        {
            for (int i = 0; i < photoSlots.Length; i++) if (equipment.PhotoAt(i) == null) return i;
            return -1;
        }

        void Refresh()
        {
            for (int i = 0; i < photoSlots.Length; i++)
                photoSlots[i].Bind(equipment.PhotoAt(i), equipment.FrameAt(i), equipment.Rules, i == selectedSlot);
            foreach (CameraPartRowView row in partRows) row.Bind(equipment.PartAt(row.Slot));
            RefreshHand();
            RefreshStats();
        }

        void RefreshHand()
        {
            IReadOnlyList<Photo> photos = album.Photos;
            while (handViews.Count < photos.Count)
            {
                EquipHandPhotoView view = Instantiate(handPhotoPrefab, handContainer);
                view.Clicked += EquipFromHand;
                view.Focused += photo => SetPreview(l => PreviewPhoto(l, photo));
                view.Unfocused += () => SetPreview(null);
                handViews.Add(view);
            }
            for (int i = 0; i < handViews.Count; i++)
            {
                bool used = i < photos.Count;
                handViews[i].gameObject.SetActive(used);
                if (used) handViews[i].Bind(photos[i], equipment.Rules.CanEquip(photos[i]));
            }
            emptyHand.SetActive(photos.Count == 0);
        }

        void SetPreview(Action<Loadout> change)
        {
            preview = change;
            RefreshStats();
        }

        void PreviewPhoto(Loadout loadout, Photo photo)
        {
            if (equipment.Rules.CanEquip(photo)) loadout.Photos[selectedSlot] = photo;
        }

        void PreviewPart(Loadout loadout, CameraPartSlot slot)
        {
            OwnedPart next = equipment.NextPart(slot);
            loadout.Parts[(int)slot] = next?.Data;
            loadout.PartLevels[(int)slot] = next?.Level ?? 0;
        }

        void PreviewLevelUp(Loadout loadout, CameraPartSlot slot)
        {
            OwnedPart part = equipment.PartAt(slot);
            if (part != null && !part.IsMaxLevel) loadout.PartLevels[(int)slot] = part.Level + 1;
        }

        /// <summary>能力の一覧を作り直す。攻撃と速さはいつも、ほかは変化があるものだけ出す</summary>
        void RefreshStats()
        {
            StatSheet current = equipment.CreateLoadout().Evaluate();
            Loadout trial = equipment.CreateLoadout();
            preview?.Invoke(trial);
            StatSheet changed = trial.Evaluate();

            int used = 0;
            foreach (PlayerStat stat in StatSheet.All)
            {
                float before = current.Get(stat), after = changed.Get(stat);
                bool always = stat == PlayerStat.Attack || stat == PlayerStat.Speed;
                if (!always && Mathf.Approximately(before, 0f) && Mathf.Approximately(after, 0f)) continue;

                if (used == statRows.Count) statRows.Add(Instantiate(statRowPrefab, statContainer));
                statRows[used].gameObject.SetActive(true);
                statRows[used].Show(stat, before, after);
                used++;
            }
            for (int i = used; i < statRows.Count; i++) statRows[i].gameObject.SetActive(false);
        }
    }
}
