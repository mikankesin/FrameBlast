using System;
using System.Collections.Generic;
using System.Text;
using FrameBlast.Equipment;
using FrameBlast.Items;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>
    /// 選んでいるアイテムの説明。カメラの部品なら、効果・強化に必要なコインと素材・付けるボタンと強化のボタンも出す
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
        [SerializeField] Button upgradeButton;

        /// <summary>付ける・外すを押したとき</summary>
        public event Action EquipClicked;
        /// <summary>強化を押したとき</summary>
        public event Action UpgradeClicked;

        void Awake()
        {
            equipButton.onClick.AddListener(() => EquipClicked?.Invoke());
            upgradeButton.onClick.AddListener(() => UpgradeClicked?.Invoke());
        }

        /// <summary>何も選んでいないとき</summary>
        public void Clear()
        {
            content.SetActive(false);
        }

        public void Show(InventoryEntry entry, PlayerInventory inventory, PlayerWallet wallet, PlayerEquipment equipment)
        {
            ItemData item = entry.Item;
            content.SetActive(true);
            icon.Show(item);
            nameLabel.text = item.DisplayName;
            rarityLabel.text = new string('★', item.Rarity.Stars());
            rarityLabel.color = item.Rarity.Color();
            descriptionLabel.text = item.Description;

            partControls.SetActive(entry.Part != null);
            switch (item)
            {
                case MaterialItemData material:
                    countLabel.text = $"素材　{inventory.CountOf(material)} 個";
                    effectsLabel.text = "";
                    break;
                case FrameData frame:
                    int owned = CountOf(equipment.OwnedFrames, frame);
                    countLabel.text = $"フレーム　{owned} 個（使っていない分 {equipment.FreeCount(frame)} 個）";
                    effectsLabel.text = $"還元率 {frame.Rate * 100f:0}%";
                    break;
                default:
                    ShowPart(entry.Part, entry.Equipped, inventory, wallet);
                    break;
            }
        }

        void ShowPart(OwnedPart part, bool equipped, PlayerInventory inventory, PlayerWallet wallet)
        {
            countLabel.text = $"{EquipmentLabels.SlotName(part.Data.Slot)}　Lv{part.Level}{(part.IsMaxLevel ? "（最大）" : "")}";
            effectsLabel.text = EffectLines(part);
            equipLabel.text = equipped ? "外す" : "付ける";

            upgradeContent.SetActive(!part.IsMaxLevel);
            if (part.IsMaxLevel) return;

            upgradeHeading.text = $"強化　Lv{part.Level} → Lv{part.Level + 1}";
            int money = part.Data.MoneyFrom(part.Level);
            moneyCost.Show(money, wallet.Money);
            IReadOnlyList<ItemCost> costs = part.Data.CostsFrom(part.Level);
            for (int i = 0; i < costViews.Length; i++)
            {
                bool used = i < costs.Count;
                costViews[i].gameObject.SetActive(used);
                if (used) costViews[i].Show(costs[i], inventory.CountOf(costs[i].Material));
            }
            upgradeButton.interactable = wallet.CanPay(money) && inventory.CanPay(costs);
        }

        /// <summary>効果を 1 行ずつ。強化で変わるものは「今 → 強化した後」にする</summary>
        static string EffectLines(OwnedPart part)
        {
            StringBuilder text = new StringBuilder();
            foreach (PartEffect effect in part.Data.Effects)
            {
                string now = EquipmentLabels.Value(effect.Stat, effect.ValueAt(part.Level));
                string next = EquipmentLabels.Value(effect.Stat, effect.ValueAt(part.IsMaxLevel ? part.Level : part.Level + 1));
                if (text.Length > 0) text.Append('\n');
                text.Append(EquipmentLabels.StatName(effect.Stat)).Append(' ').Append(now);
                if (next != now) text.Append(" <color=#8CE680>→ ").Append(next).Append("</color>");
            }
            return text.ToString();
        }

        static int CountOf(IReadOnlyList<FrameData> frames, FrameData frame)
        {
            int count = 0;
            foreach (FrameData owned in frames) if (owned == frame) count++;
            return count;
        }
    }
}
