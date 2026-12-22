using System;
using FrameBlast.Equipment;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>カメラの部品 1 か所の表示と操作（付け替え・詳細）</summary>
    public class CameraPartRowView : MonoBehaviour
    {
        [Tooltip("この行が受け持つ場所")]
        [SerializeField] CameraPartSlot slot;
        [SerializeField] TMP_Text slotLabel;
        [SerializeField] TMP_Text nameLabel;
        [SerializeField] TMP_Text effectsLabel;
        [SerializeField] Button changeButton;
        [SerializeField] FocusNotifier changeFocus;
        [Tooltip("持ち物画面で、この部品の説明を開く")]
        [SerializeField] Button detailButton;

        public CameraPartSlot Slot => slot;

        public event Action ChangeClicked;
        public event Action DetailClicked;
        public event Action ChangeFocused;
        public event Action Unfocused;

        void Awake()
        {
            changeButton.onClick.AddListener(() => ChangeClicked?.Invoke());
            detailButton.onClick.AddListener(() => DetailClicked?.Invoke());
            changeFocus.Focused += () => ChangeFocused?.Invoke();
            changeFocus.Unfocused += () => Unfocused?.Invoke();
        }

        public void Bind(OwnedPart part)
        {
            slotLabel.text = EquipmentLabels.SlotName(slot);
            nameLabel.text = part != null ? $"{part.Data.DisplayName}<size=75%>　Lv{part.Level}</size>" : "標準";
            effectsLabel.text = part != null ? EquipmentLabels.Effects(part.Data, part.Level) : "効果なし";
            detailButton.interactable = part != null;
        }
    }
}
