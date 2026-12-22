using FrameBlast.Items;
using TMPro;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>「手に入れた」の表示 1 行。しばらくすると薄くなって消える</summary>
    public class ItemToastView : MonoBehaviour
    {
        [SerializeField] ItemIconView icon;
        [SerializeField] TMP_Text label;
        [SerializeField] CanvasGroup group;
        [Tooltip("横にすべり込ませる中身")]
        [SerializeField] RectTransform content;
        [Tooltip("出ている時間（秒）")]
        [SerializeField, Min(0.1f)] float showTime = 3f;
        [Tooltip("すべり込む時間と、薄くなって消える時間（秒）")]
        [SerializeField, Min(0.01f)] float fadeTime = 0.25f;
        [Tooltip("すべり込む距離")]
        [SerializeField] float slide = 60f;

        int count;
        float age;

        public ItemData Item { get; private set; }
        public bool IsFinished => age >= showTime;

        public void Show(ItemData item, int amount)
        {
            Item = item;
            count = 0;
            age = 0f;
            icon.Show(item);
            Add(amount);
            Animate();
        }

        /// <summary>同じものを続けて手に入れたとき、数を足して出し直す</summary>
        public void Add(int amount)
        {
            count += amount;
            label.text = $"{Item.DisplayName}　×{count}";
            age = Mathf.Min(age, fadeTime);
        }

        void Update()
        {
            age += Time.deltaTime;
            Animate();
        }

        void Animate()
        {
            float entered = Mathf.Clamp01(age / fadeTime);
            float left = Mathf.Clamp01((showTime - age) / fadeTime);
            group.alpha = entered * left;
            float remaining = 1f - entered;
            content.anchoredPosition = new Vector2(-slide * remaining * remaining, content.anchoredPosition.y);
        }
    }
}
