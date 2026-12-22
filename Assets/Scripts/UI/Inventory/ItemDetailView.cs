using System;
using System.Collections.Generic;
using FrameBlast.Combat;
using FrameBlast.Equipment;
using FrameBlast.Items;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>
    /// 選んでいるアイテムの説明。カメラの部品なら、効果・強化に必要なコインと素材・付けるボタンも出す（強化は作業台でする）。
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
        [Tooltip("まだ強化できるときだけ出すもの")]
        [SerializeField] GameObject upgradeContent;
        [SerializeField] TMP_Text upgradeHeading;
        [SerializeField] MoneyCostView moneyCost;
        [SerializeField] ItemCostView[] costViews;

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

        public void Show(InventoryEntry entry, PlayerInventory inventory, PlayerWallet wallet, PlayerEquipment equipment, Health health)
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
                    ShowPart(entry.Part, entry.Equipped, inventory, wallet);
                    break;
            }
        }

        void ShowPart(OwnedPart part, bool equipped, PlayerInventory inventory, PlayerWallet wallet)
        {
            countLabel.text = $"{EquipmentLabels.SlotName(part.Data.Slot)}　Lv{part.Level}{(part.IsMaxLevel ? "（最大）" : "")}";
            effectsLabel.text = EquipmentLabels.EffectLines(part);
            equipLabel.text = equipped ? "外す" : "付ける";

            upgradeContent.SetActive(!part.IsMaxLevel);
            if (part.IsMaxLevel) return;

            upgradeHeading.text = $"強化　Lv{part.Level} → Lv{part.Level + 1}";
            moneyCost.Show(part.Data.MoneyFrom(part.Level), wallet.Money);
            IReadOnlyList<ItemCost> costs = part.Data.CostsFrom(part.Level);
            for (int i = 0; i < costViews.Length; i++)
            {
                bool used = i < costs.Count;
                costViews[i].gameObject.SetActive(used);
                if (used) costViews[i].Show(costs[i], inventory.CountOf(costs[i].Material));
            }
        }
    }
}
