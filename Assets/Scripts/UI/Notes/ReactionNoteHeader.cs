using FrameBlast.Combat;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>反応の表の見出し。属性の名前と色</summary>
    public class ReactionNoteHeader : MonoBehaviour
    {
        [SerializeField] TMP_Text label;
        [SerializeField] Graphic dot;

        /// <summary>None なら、空のマスにする（表の左上の角）</summary>
        public void Show(Element element)
        {
            bool used = element != Element.None;
            label.text = used ? ReactionText.NameOf(element) : "";
            dot.enabled = used;
            dot.color = ElementColors.For(element);
        }
    }
}
