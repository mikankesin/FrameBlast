using System;
using System.Collections.Generic;
using FrameBlast.Decorations;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>デコの画面の、ペンの色と太さを選ぶページ</summary>
    public class DecoPenPage : MonoBehaviour
    {
        [SerializeField] DecoSet set;
        [Tooltip("色のマス")]
        [SerializeField] DecoCellView cellPrefab;
        [SerializeField] RectTransform colorContainer;
        [Tooltip("太さのマス（細い順。DecoSet の太さと同じ数）")]
        [SerializeField] DecoCellView[] widthCells;
        [SerializeField] int color = 2;
        [SerializeField] int width = 1;

        readonly List<DecoCellView> colorCells = new List<DecoCellView>();

        /// <summary>キーかゲームパッドで、色か太さを決めたとき（続けて、写真に書けるようにする）</summary>
        public event Action Submitted;

        public int Color => color;
        public float Width => set.PenWidths[width];

        void Awake()
        {
            for (int i = 0; i < set.Colors.Count; i++)
            {
                int index = i;
                DecoCellView cell = Instantiate(cellPrefab, colorContainer);
                cell.Show(set.Colors[i]);
                cell.SetBadge(false);
                cell.Chosen += bySubmit => Choose(index, width, bySubmit);
                colorCells.Add(cell);
            }
            for (int i = 0; i < widthCells.Length; i++)
            {
                int index = i;
                widthCells[i].Chosen += bySubmit => Choose(color, index, bySubmit);
            }
            Refresh();
        }

        void Choose(int newColor, int newWidth, bool bySubmit)
        {
            color = newColor;
            width = newWidth;
            Refresh();
            if (bySubmit) Submitted?.Invoke();
        }

        void Refresh()
        {
            for (int i = 0; i < colorCells.Count; i++) colorCells[i].SetSelected(i == color);
            for (int i = 0; i < widthCells.Length; i++)
            {
                widthCells[i].SetSelected(i == width);
                widthCells[i].Show(set.Colors[color]);
            }
        }
    }
}
