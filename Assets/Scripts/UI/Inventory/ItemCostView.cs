using FrameBlast.Items;
using TMPro;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>強化に必要な素材 1 つの表示。「持っている数 / 必要な数」で、足りなければ赤くする</summary>
    public class ItemCostView : MonoBehaviour
    {
        [SerializeField] ItemIconView icon;
        [SerializeField] TMP_Text nameLabel;
        [SerializeField] TMP_Text countLabel;
        [SerializeField] Color enoughColor = new Color(0.96f, 0.94f, 0.9f);
        [SerializeField] Color lackingColor = new Color(1f, 0.5f, 0.42f);

        public void Show(ItemCost cost, int owned)
        {
            icon.Show(cost.Material);
            nameLabel.text = cost.Material.DisplayName;
            countLabel.text = $"{owned} / {cost.Count}";
            countLabel.color = owned >= cost.Count ? enoughColor : lackingColor;
        }
    }
}
