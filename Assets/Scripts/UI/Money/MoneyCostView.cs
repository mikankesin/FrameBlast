using TMPro;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>必要なコイン、またはもらえるコインの表示。必要なコインは「持っている数 / 必要な数」で、足りなければ赤くする</summary>
    public class MoneyCostView : MonoBehaviour
    {
        [SerializeField] TMP_Text label;
        [SerializeField] Color enoughColor = new Color(0.96f, 0.94f, 0.9f);
        [SerializeField] Color lackingColor = new Color(1f, 0.5f, 0.42f);

        /// <summary>もらえるコイン</summary>
        public void ShowGain(int amount)
        {
            label.text = $"+{amount:N0}";
            label.color = enoughColor;
        }

        /// <summary>必要なコイン</summary>
        public void Show(int cost, int owned)
        {
            label.text = $"{owned:N0} / {cost:N0}";
            label.color = owned >= cost ? enoughColor : lackingColor;
        }
    }
}
