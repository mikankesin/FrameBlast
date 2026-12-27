using TMPro;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>案内の中に出す、ボタンの絵</summary>
    public class GuideKeyView : MonoBehaviour
    {
        [SerializeField] TMP_Text label;

        public void Show(string keyName) => label.text = keyName;
    }
}
