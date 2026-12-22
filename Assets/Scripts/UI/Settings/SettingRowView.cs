using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>
    /// 設定の 1 行。左右のキーか、両側の矢印で選ぶ。数の設定なら、バーも出せる。
    /// 上下のキーでは、となりの行に動く。
    /// </summary>
    public class SettingRowView : Selectable, ISubmitHandler
    {
        [SerializeField] TMP_Text valueLabel;
        [SerializeField] Button previousButton;
        [SerializeField] Button nextButton;
        [Tooltip("選んでいるときだけ出す縁")]
        [SerializeField] GameObject selectedOutline;
        [Tooltip("数の設定だけに付ける")]
        [SerializeField] SettingBar bar;
        [SerializeField] UiSoundSet sounds;
        [Tooltip("選んでいるときに、画面の下に出す説明")]
        [SerializeField, TextArea] string description;

        IReadOnlyList<string> options = Array.Empty<string>();
        int index;

        public string Description => description;

        /// <summary>別のものを選んだとき。何番目かを渡す</summary>
        public event Action<int> Changed;
        /// <summary>この行に来たとき</summary>
        public event Action<SettingRowView> Focused;

        protected override void Awake()
        {
            base.Awake();
            if (!Application.isPlaying) return;
            selectedOutline.SetActive(false);
            previousButton.onClick.AddListener(() => Choose(index - 1));
            nextButton.onClick.AddListener(() => Choose(index + 1));
            if (bar != null) bar.Moved += amount => Choose(Mathf.RoundToInt(amount * (options.Count - 1)));
        }

        /// <summary>選べるものと、今選んでいるものを出す</summary>
        public void Show(IReadOnlyList<string> newOptions, int selected)
        {
            options = newOptions;
            index = Mathf.Clamp(selected, 0, options.Count - 1);
            Refresh();
        }

        void Choose(int next)
        {
            Select();
            next = Mathf.Clamp(next, 0, options.Count - 1);
            if (next == index) return;
            index = next;
            Refresh();
            Changed?.Invoke(index);
            // 音量を変えたときに、変えたあとの大きさで聞こえるように、最後に鳴らす
            sounds.Play(UiSound.Change);
        }

        void Refresh()
        {
            valueLabel.text = options[index];
            previousButton.interactable = index > 0;
            nextButton.interactable = index < options.Count - 1;
            if (bar != null) bar.Show(options.Count > 1 ? index / (options.Count - 1f) : 0f);
        }

        public override void OnMove(AxisEventData eventData)
        {
            if (eventData.moveDir == MoveDirection.Left) Choose(index - 1);
            else if (eventData.moveDir == MoveDirection.Right) Choose(index + 1);
            else base.OnMove(eventData);
        }

        /// <summary>決定で次のものにする。最後まで来たら最初に戻る（オン・オフをすぐ切り替えられるように）</summary>
        public void OnSubmit(BaseEventData eventData)
        {
            if (bar == null) Choose((index + 1) % options.Count);
        }

        public override void OnSelect(BaseEventData eventData)
        {
            base.OnSelect(eventData);
            selectedOutline.SetActive(true);
            Focused?.Invoke(this);
        }

        public override void OnDeselect(BaseEventData eventData)
        {
            base.OnDeselect(eventData);
            selectedOutline.SetActive(false);
        }

        public override void OnPointerEnter(PointerEventData eventData)
        {
            base.OnPointerEnter(eventData);
            if (!eventData.dragging) Select();
        }
    }
}
