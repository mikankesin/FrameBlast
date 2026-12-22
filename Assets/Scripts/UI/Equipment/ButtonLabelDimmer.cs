using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>ボタンが押せないとき、文字も薄くする</summary>
    [RequireComponent(typeof(Button))]
    public class ButtonLabelDimmer : MonoBehaviour
    {
        [SerializeField] TMP_Text label;
        [Tooltip("押せないときの文字の濃さ")]
        [SerializeField, Range(0f, 1f)] float disabledAlpha = 0.3f;

        Button button;

        void Awake()
        {
            button = GetComponent<Button>();
        }

        void LateUpdate()
        {
            float alpha = button.interactable ? 1f : disabledAlpha;
            if (!Mathf.Approximately(label.alpha, alpha)) label.alpha = alpha;
        }
    }
}
