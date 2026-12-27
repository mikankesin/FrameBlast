using System;
using FrameBlast.Dungeons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>行き先を選ぶ画面の 1 行。ダンジョン 1 つの名前を出す</summary>
    [RequireComponent(typeof(MenuButtonView), typeof(FocusNotifier), typeof(LayoutElement))]
    public class DungeonRowView : MonoBehaviour
    {
        [SerializeField] TMP_Text label;
        [Tooltip("見出しの大きさ（名前に比べた割合）")]
        [SerializeField, Range(0.3f, 1f)] float headingScale = 0.72f;
        [Tooltip("名前をそろえる位置（文字の左端から）")]
        [SerializeField, Min(0f)] float titleOffset = 200f;

        MenuButtonView button;

        public DungeonStage Stage { get; private set; }

        /// <summary>これを選んでいる状態になったとき</summary>
        public event Action<DungeonRowView> Focused;
        /// <summary>これに決めたとき</summary>
        public event Action<DungeonRowView> Chosen;

        void Awake()
        {
            button = GetComponent<MenuButtonView>();
            button.Clicked += () => Chosen?.Invoke(this);
            GetComponent<FocusNotifier>().Focused += () => Focused?.Invoke(this);
        }

        public void Show(DungeonStage stage)
        {
            Stage = stage;
            label.text = $"<size={headingScale * 100f:0}%>{stage.Heading}</size><pos={titleOffset:0}>{stage.Title}";
        }

        public void Select() => button.Select();
    }
}
