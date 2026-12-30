using TMPro;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>クエストの目的 1 つの行。済んだものは薄くして、印を付ける</summary>
    public class QuestStepView : MonoBehaviour
    {
        [SerializeField] TMP_Text label;
        [SerializeField] TMP_Text hintLabel;
        [SerializeField] GameObject doneMark;
        [SerializeField] GameObject currentMark;
        [SerializeField] Color currentColor = new Color(0.98f, 0.95f, 0.88f);
        [SerializeField] Color doneColor = new Color(0.62f, 0.6f, 0.56f);

        public void Show(string text, string hint, bool done)
        {
            label.text = text;
            label.color = done ? doneColor : currentColor;
            hintLabel.text = done ? "" : hint;
            doneMark.SetActive(done);
            currentMark.SetActive(!done);
        }
    }
}
