using System;
using FrameBlast.Travel;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>地図の上の印 1 つ。まだ撮っていない目印は、小さく薄い「？」になる</summary>
    [RequireComponent(typeof(Button), typeof(FocusNotifier))]
    public class TravelPinView : MonoBehaviour, IPointerEnterHandler
    {
        [SerializeField] Image gem;
        [Tooltip("まだ撮っていないときに出すもの（？）")]
        [SerializeField] GameObject unknown;
        [Tooltip("選んでいるときに出す輪")]
        [SerializeField] CanvasGroup ring;
        [SerializeField] Color placeColor = new Color(0.93f, 0.9f, 0.85f);
        [SerializeField] Color dungeonColor = new Color(0.95f, 0.72f, 0.36f);
        [SerializeField] Color unknownColor = new Color(0.36f, 0.4f, 0.48f, 0.9f);
        [Tooltip("選んでいるときの大きさ（倍）")]
        [SerializeField, Min(1f)] float selectedScale = 1.3f;
        [SerializeField, Min(0.01f)] float changeTime = 0.12f;

        Button button;
        bool isFocused;
        float amount;

        public TravelPoint Point { get; private set; }
        public bool IsKnown { get; private set; }

        /// <summary>これを選んでいる状態になったとき</summary>
        public event Action<TravelPinView> Focused;
        /// <summary>これに決めたとき</summary>
        public event Action<TravelPinView> Chosen;

        void Awake()
        {
            button = GetComponent<Button>();
            button.onClick.AddListener(() => Chosen?.Invoke(this));
            FocusNotifier focus = GetComponent<FocusNotifier>();
            focus.Focused += () => Focused?.Invoke(this);
        }

        public void Show(TravelPoint point, bool isKnown)
        {
            Point = point;
            IsKnown = isKnown;
            gem.color = !isKnown ? unknownColor : point.IsDungeon ? dungeonColor : placeColor;
            unknown.SetActive(!isKnown);
        }

        public void Select() => button.Select();

        public void OnPointerEnter(PointerEventData eventData) => button.Select();

        /// <summary>選んでいる見た目にするか</summary>
        public void SetFocused(bool focused) => isFocused = focused;

        void Update()
        {
            amount = Mathf.MoveTowards(amount, isFocused ? 1f : 0f, Time.unscaledDeltaTime / changeTime);
            ring.alpha = amount;
            transform.localScale = Vector3.one * Mathf.Lerp(1f, selectedScale, amount);
        }
    }
}
