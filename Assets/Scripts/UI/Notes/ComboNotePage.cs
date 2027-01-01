using System;
using FrameBlast.Combat;
using FrameBlast.Photography;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FrameBlast.UI
{
    /// <summary>遊び方メモの「コンボ」。威力の倍率は、実際に使っている決まり（PhotoComboRules）から出す</summary>
    public class ComboNotePage : MonoBehaviour
    {
        [Serializable]
        class Card
        {
            public ComboKind kind;
            public TMP_Text powerLabel;
        }

        [SerializeField] PhotoLauncher launcher;
        [SerializeField] Card[] cards = new Card[0];

        [Header("撃ち方")]
        [SerializeField] TMP_Text howLabel;
        [Tooltip("InputSystem_Actions の Player/Next・Mark・FireAll")]
        [SerializeField] InputActionReference selectAction;
        [SerializeField] InputActionReference markAction;
        [SerializeField] InputActionReference fireAllAction;

        void OnEnable()
        {
            foreach (Card card in cards) card.powerLabel.text = $"威力　{launcher.ComboRules.MultiplierOf(card.kind):0.##} 倍";
            howLabel.text = $"{InputLabels.InText(selectAction.action)}で手札の写真を選び、{InputLabels.InText(markAction.action)}で印を付けて、{InputLabels.InText(fireAllAction.action)}でまとめて撃つ";
        }
    }
}
