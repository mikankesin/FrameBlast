using System;
using FrameBlast.Combat;
using FrameBlast.Equipment;
using FrameBlast.Items;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>
    /// 選んでいるアイテムの説明。カメラの部品なら、今の効果と付けるボタンも出す（強化のことは作業台の画面だけに出す）。
    /// 回復アイテムなら、今の体力と、使うボタンを出す
    /// </summary>
    public class ItemDetailView : MonoBehaviour
    {
        [Header("共通")]
        [Tooltip("何か選んでいるときだけ出すもの")]
        [SerializeField] GameObject content;
        [SerializeField] ItemIconView icon;
        [SerializeField] TMP_Text nameLabel;
        [SerializeField] TMP_Text rarityLabel;
        [SerializeField] TMP_Text countLabel;
        [SerializeField] TMP_Text descriptionLabel;
        [Tooltip("部品の効果・フレームの還元率")]
        [SerializeField] TMP_Text effectsLabel;

        [Header("カメラの部品")]
        [Tooltip("カメラの部品のときだけ出すもの")]
        [SerializeField] GameObject partControls;
        [SerializeField] Button equipButton;
        [SerializeField] TMP_Text equipLabel;
        [Tooltip("「強化は作業台で」の案内。まだ強化できるときだけ出す")]
        [SerializeField] GameObject workbenchHint;

        [Header("回復アイテム")]
        [Tooltip("回復アイテムのときだけ出すもの")]
        [SerializeField] GameObject useControls;
        [SerializeField] Button useButton;

        /// <summary>付ける・外すを押したとき</summary>
        public event Action EquipClicked;
        /// <summary>使うを押したとき</summary>
        public event Action UseClicked;

        void Awake()
        {
            equipButton.onClick.AddListener(() => EquipClicked?.Invoke());
            useButton.onClick.AddListener(() => UseClicked?.Invoke());
        }

        /// <summary>何も選んでいないとき</summary>
        public void Clear()
        {
            content.SetActive(false);
        }

        public void Show(InventoryEntry entry, PlayerInventory inventory, PlayerEquipment equipment, Health health)
        {
            ItemData item = entry.Item;
            content.SetActive(true);
            icon.Show(item);
            nameLabel.text = item.DisplayName;
            rarityLabel.text = new string('★', item.Rarity.Stars());
            descriptionLabel.text = item.Description;

            partControls.SetActive(entry.Part != null);
            useControls.SetActive(item is HealingItemData);
            switch (item)
            {
                case MaterialItemData material:
                    countLabel.text = $"素材　{inventory.CountOf(material)} 個";
                    effectsLabel.text = "";
                    break;
                case HealingItemData healing:
                    countLabel.text = $"{EquipmentLabels.KindName(healing)}　{inventory.CountOf(healing)} 個";
                    effectsLabel.text = $"{EquipmentLabels.EffectLines(healing)}\n今の体力 {Mathf.CeilToInt(health.Current)} / {health.Max:0}";
                    useButton.interactable = !health.IsFull;
                    break;
                case CaptureCameraData captureCamera:
                    countLabel.text = $"{EquipmentLabels.KindName(captureCamera)}　{inventory.CountOf(captureCamera)} 個";
                    effectsLabel.text = EquipmentLabels.EffectLines(captureCamera);
                    break;
                case FrameData frame:
                    int owned = equipment.CountOf(frame);
                    countLabel.text = $"フレーム　{owned} 個（使っていない分 {equipment.FreeCount(frame)} 個）";
                    effectsLabel.text = EquipmentLabels.EffectLines(frame);
                    break;
                default:
                    ShowPart(entry.Part, entry.Equipped);
                    break;
            }
        }

        void ShowPart(OwnedPart part, bool equipped)
        {
            countLabel.text = $"{EquipmentLabels.SlotName(part.Data.Slot)}　Lv{part.Level}{(part.IsMaxLevel ? "（最大）" : "")}";
            effectsLabel.text = EquipmentLabels.EffectLines(part.Data, part.Level, part.Level);
            equipLabel.text = equipped ? "外す" : "付ける";
            workbenchHint.SetActive(!part.IsMaxLevel);
        }
    }
}
