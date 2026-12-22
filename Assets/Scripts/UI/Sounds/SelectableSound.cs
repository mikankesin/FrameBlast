using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>
    /// ボタンや設定の行に付けて、選んだとき・押したときの音を鳴らす。
    /// 画面を開いたときに、はじめから選ばれているものでは鳴らさない。
    /// </summary>
    [RequireComponent(typeof(Selectable))]
    public class SelectableSound : MonoBehaviour, ISelectHandler, IPointerEnterHandler, IPointerDownHandler, IPointerClickHandler
    {
        /// <summary>出てきてからこの時間（秒）は、マウスが上にあっても鳴らさない</summary>
        const float QuietTime = 0.15f;

        [SerializeField] UiSoundSet sounds;
        [Tooltip("押したときの音。押した結果で音が変わるもの（装備する・買うなど）は、None にする")]
        [SerializeField] UiSound click = UiSound.Confirm;

        Selectable selectable;
        float enabledTime;
        bool blockedOnPress;

        void Awake()
        {
            selectable = GetComponent<Selectable>();
            if (selectable is Button button) button.onClick.AddListener(() => sounds.Play(click));
        }

        void OnEnable() => enabledTime = Time.unscaledTime;

        /// <summary>キーやスティックで動いてきたときだけ鳴らす</summary>
        public void OnSelect(BaseEventData eventData)
        {
            if (eventData is AxisEventData) sounds.Play(UiSound.Select);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (eventData.dragging || !selectable.IsInteractable() || Time.unscaledTime - enabledTime < QuietTime) return;
            sounds.Play(UiSound.Select);
        }

        // 押した結果で押せなくなることがあるので、押す前の状態を覚えておく
        public void OnPointerDown(PointerEventData eventData) => blockedOnPress = !selectable.IsInteractable();

        public void OnPointerClick(PointerEventData eventData)
        {
            if (blockedOnPress) sounds.Play(UiSound.Error);
        }
    }
}
