using System;
using FrameBlast.Items;
using FrameBlast.Photography;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>お店と作業台で選んでいるものの説明。必要なもの・数の選択・実行のボタンを出す</summary>
    public class TradeDetailView : MonoBehaviour
    {
        [Tooltip("何か選んでいるときだけ出すもの")]
        [SerializeField] GameObject content;
        [SerializeField] ItemIconView icon;
        [SerializeField] TMP_Text nameLabel;
        [SerializeField] TMP_Text rarityLabel;
        [SerializeField] TMP_Text statusLabel;
        [SerializeField] TMP_Text descriptionLabel;
        [SerializeField] TMP_Text effectsLabel;
        [Tooltip("写真のときだけ出す、大きな絵の枠")]
        [SerializeField] GameObject print;
        [Tooltip("大きな絵")]
        [SerializeField] RawImage printPicture;

        [Header("必要なもの")]
        [SerializeField] TMP_Text headingLabel;
        [SerializeField] MoneyCostView money;
        [SerializeField] ItemCostView[] costViews;

        [Header("数")]
        [Tooltip("数を選べるときだけ出すもの")]
        [SerializeField] GameObject countControls;
        [SerializeField] Button lessButton;
        [SerializeField] Button moreButton;
        [SerializeField] Button maxButton;
        [SerializeField] TMP_Text countLabel;

        [Header("実行")]
        [SerializeField] Button actionButton;
        [SerializeField] TMP_Text actionLabel;
        [Tooltip("できない理由")]
        [SerializeField] TMP_Text blockedLabel;

        TradeEntry entry;
        PlayerItems items;
        int count = 1;

        /// <summary>実行のボタンを押したとき。選んでいる数を渡す</summary>
        public event Action<int> Confirmed;

        void Awake()
        {
            lessButton.onClick.AddListener(() => SetCount(count - 1));
            moreButton.onClick.AddListener(() => SetCount(count + 1));
            maxButton.onClick.AddListener(() => SetCount(entry.MaxCount));
            actionButton.onClick.AddListener(() => Confirmed?.Invoke(count));
        }

        /// <summary>何も選んでいないとき</summary>
        public void Clear()
        {
            content.SetActive(false);
        }

        /// <param name="resetCount">数を 1 に戻すか（別のものを選んだとき）</param>
        public void Show(TradeEntry shown, PlayerItems playerItems, bool resetCount)
        {
            entry = shown;
            items = playerItems;
            content.SetActive(true);
            print.SetActive(shown.Photo != null);
            if (shown.Photo != null) ShowPhoto(shown.Photo);
            else ShowItem(shown.Item);
            statusLabel.text = shown.Status;
            effectsLabel.text = shown.Effects;
            headingLabel.text = shown.Heading;
            countControls.SetActive(shown.CanChooseCount);
            actionLabel.text = shown.ActionLabel;
            actionButton.interactable = shown.MaxCount > 0;
            blockedLabel.text = shown.BlockedReason;
            SetCount(resetCount ? 1 : count);
        }

        void ShowItem(ItemData item)
        {
            icon.Show(item);
            nameLabel.text = item.DisplayName;
            rarityLabel.text = new string('★', item.Rarity.Stars());
            descriptionLabel.text = item.Description;
        }

        void ShowPhoto(Photo photo)
        {
            icon.Show(photo);
            PhotoPictureFitter.Show(printPicture, photo.Image);
            nameLabel.text = photo.Subject.DisplayName;
            rarityLabel.text = $"{PhotoLabels.KindName(photo.Kind)}の写真";
            descriptionLabel.text = PhotoLabels.Detail(photo);
        }

        void SetCount(int value)
        {
            count = Mathf.Clamp(value, 1, Mathf.Max(1, entry.MaxCount));
            countLabel.text = count.ToString();
            lessButton.interactable = count > 1;
            moreButton.interactable = maxButton.interactable = count < entry.MaxCount;

            money.gameObject.SetActive(entry.Money > 0);
            if (entry.MoneyIsGain) money.ShowGain(entry.Money * count);
            else money.Show(entry.Money * count, items.Wallet.Money);

            for (int i = 0; i < costViews.Length; i++)
            {
                bool used = i < entry.Costs.Count;
                costViews[i].gameObject.SetActive(used);
                if (used) costViews[i].Show(entry.Costs[i], items.Inventory.CountOf(entry.Costs[i].Material), count);
            }
        }
    }
}
