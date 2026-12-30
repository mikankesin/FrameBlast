using System;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>0〜1 の値を、バーか、左右のボタンで変える行</summary>
    public class DecoBarView : MonoBehaviour
    {
        [SerializeField] SettingBar bar;
        [SerializeField] Button previousButton;
        [SerializeField] Button nextButton;
        [Tooltip("ボタン 1 回で変わる量")]
        [SerializeField, Range(0.01f, 0.5f)] float step = 0.1f;

        float amount;

        public event Action<float> Changed;

        void Awake()
        {
            bar.Moved += Set;
            previousButton.onClick.AddListener(() => Set(amount - step));
            nextButton.onClick.AddListener(() => Set(amount + step));
        }

        public void Show(float value)
        {
            amount = value;
            bar.Show(value);
        }

        void Set(float value)
        {
            // セーブに短く残るように、細かい端数は切る
            value = Mathf.Round(Mathf.Clamp01(value) * 100f) / 100f;
            if (value != amount) Changed?.Invoke(value);
        }
    }
}
