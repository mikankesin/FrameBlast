using TMPro;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>必要なコインの表示。「持っている数 / 必要な数」で、足りなければ赤くする</summary>
    public class MoneyCostView : MonoBehaviour
    {
        [SerializeField] TMP_Text label;
        [SerializeField] Color enoughColor = new Color(0.96f, 0.94f, 0.9f);
        [SerializeField] Color lackingColor = new Color(1f, 0.5f, 0.42f);

        public void Show(int cost, int owned)
        {
            label.text = $"{owned:N0} / {cost:N0}";
            label.color = owned >= cost ? enoughColor : lackingColor;
        }
    }
}
