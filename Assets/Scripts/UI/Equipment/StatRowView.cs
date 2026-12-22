using FrameBlast.Equipment;
using TMPro;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>能力 1 つの表示。付け替えると変わるときは「今 → 変えた後」を出す</summary>
    public class StatRowView : MonoBehaviour
    {
        [SerializeField] TMP_Text nameLabel;
        [SerializeField] TMP_Text valueLabel;
        [Tooltip("ふだんの値の色")]
        [SerializeField] Color normalColor = Color.white;
        [Tooltip("付け替えると良くなるときの色")]
        [SerializeField] Color betterColor = new Color(0.55f, 0.9f, 0.5f);
        [Tooltip("付け替えると悪くなるときの色")]
        [SerializeField] Color worseColor = new Color(1f, 0.5f, 0.42f);

        public void Show(PlayerStat stat, float current, float preview)
        {
            string before = EquipmentLabels.Value(stat, current);
            string after = EquipmentLabels.Value(stat, preview);
            nameLabel.text = EquipmentLabels.StatName(stat);

            if (before == after)
            {
                valueLabel.text = before;
                valueLabel.color = normalColor;
                return;
            }

            // 視野は、広いほうが良いとも狭いほうが良いとも言えないので、色を付けない
            bool better = preview > current != EquipmentLabels.LowerIsBetter(stat);
            valueLabel.text = $"{before} → {after}";
            valueLabel.color = stat == PlayerStat.FieldOfView ? normalColor : better ? betterColor : worseColor;
        }
    }
}
