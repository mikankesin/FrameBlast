using System;
using System.Collections.Generic;
using FrameBlast.Decorations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>柄・色・形・太さ・四隅のかざりを選んで、自分のフレームを作るところ。気に入ったら、マイフレームに残せる</summary>
    public class DecoFrameMaker : MonoBehaviour
    {
        [SerializeField] DecoSet set;
        [Tooltip("プレイヤーのマイフレーム")]
        [SerializeField] MyFrames myFrames;

        [Header("選ぶところ")]
        [Tooltip("柄のマス")]
        [SerializeField] DecoCellView patternPrefab;
        [Tooltip("色のマス")]
        [SerializeField] DecoCellView colorPrefab;
        [SerializeField] RectTransform patternContainer;
        [SerializeField] RectTransform baseColorContainer;
        [SerializeField] RectTransform patternColorContainer;
        [Tooltip("内側の形のマス（DecoEdge の順）")]
        [SerializeField] DecoCellView[] edgeCells;
        [SerializeField] DecoBarView widthBar;
        [SerializeField] DecoBarView roundBar;

        [Header("四隅のかざり")]
        [SerializeField] Button previousCorner;
        [SerializeField] Button nextCorner;
        [SerializeField] RawImage cornerPicture;
        [SerializeField] AspectRatioFitter cornerFitter;
        [Tooltip("かざりを付けていないときに出す文字")]
        [SerializeField] GameObject noCorner;

        [Header("残す")]
        [SerializeField] Button keepButton;
        [SerializeField] TMP_Text keepLabel;
        [Tooltip("フレームを選んでいないときに、作り始める元になるもの")]
        [SerializeField] DecoFrame first = new DecoFrame();

        readonly List<DecoCellView> patternCells = new List<DecoCellView>();
        readonly List<DecoCellView> baseCells = new List<DecoCellView>();
        readonly List<DecoCellView> patternColorCells = new List<DecoCellView>();
        DecoFrame frame = new DecoFrame();

        /// <summary>フレームを変えたとき。続けて変えている間は、同じ名前（2 つめ）を渡す</summary>
        public event Action<DecoFrame, string> Changed;
        /// <summary>マイフレームに残す・消すを押したとき</summary>
        public event Action KeepClicked;

        void Awake()
        {
            foreach (DecoPicture pattern in set.Patterns)
            {
                Make(patternPrefab, patternContainer, patternCells, () => Change(f => f.pattern = pattern.Id)).Show(pattern.Texture);
            }
            for (int i = 0; i < set.Colors.Count; i++)
            {
                int index = i;
                Make(colorPrefab, baseColorContainer, baseCells, () => Change(f => f.baseColor = index)).Show(set.Colors[i]);
                Make(colorPrefab, patternColorContainer, patternColorCells, () => Change(f => f.patternColor = index)).Show(set.Colors[i]);
            }
            for (int i = 0; i < edgeCells.Length; i++)
            {
                DecoEdge edge = (DecoEdge)i;
                edgeCells[i].Chosen += _ => Change(f => f.edge = edge);
            }
            widthBar.Changed += value => Change(f => f.width = value, "width");
            roundBar.Changed += value => Change(f => f.round = value, "round");
            previousCorner.onClick.AddListener(() => MoveCorner(-1));
            nextCorner.onClick.AddListener(() => MoveCorner(1));
            keepButton.onClick.AddListener(() => KeepClicked?.Invoke());
        }

        static DecoCellView Make(DecoCellView prefab, RectTransform container, List<DecoCellView> cells, Action onChosen)
        {
            DecoCellView cell = Instantiate(prefab, container);
            cell.SetBadge(false);
            cell.Chosen += _ => onChosen();
            cells.Add(cell);
            return cell;
        }

        /// <summary>今のフレームの中身を出す。柄から作ったものでなければ、始めの形を出しておく</summary>
        public void Show(DecoFrame current)
        {
            bool isMade = !current.IsNone && !current.IsImage;
            frame = (isMade ? current : first).Clone();

            for (int i = 0; i < patternCells.Count; i++) patternCells[i].SetSelected(isMade && set.Patterns[i].Id == frame.pattern);
            for (int i = 0; i < baseCells.Count; i++) baseCells[i].SetSelected(isMade && i == frame.baseColor);
            for (int i = 0; i < patternColorCells.Count; i++) patternColorCells[i].SetSelected(isMade && i == frame.patternColor);
            for (int i = 0; i < edgeCells.Length; i++) edgeCells[i].SetSelected(isMade && i == (int)frame.edge);
            widthBar.Show(frame.width);
            roundBar.Show(frame.round);

            Texture corner = string.IsNullOrEmpty(frame.corner) ? null : set.FindStamp(frame.corner);
            cornerPicture.texture = corner;
            cornerPicture.enabled = corner != null;
            if (corner != null) cornerFitter.aspectRatio = (float)corner.width / corner.height;
            noCorner.SetActive(corner == null);

            bool isKept = isMade && myFrames.Contains(frame);
            keepButton.interactable = isMade && (isKept || !myFrames.IsFull);
            keepLabel.text = isKept ? "マイフレームから消す" : myFrames.IsFull ? "マイフレームがいっぱいです" : "マイフレームに残す";
        }

        void MoveCorner(int offset)
        {
            // 0 は「なし」で、1 からスタンプが並ぶ
            int count = set.Stamps.Count + 1, index = 0;
            for (int i = 0; i < set.Stamps.Count; i++) if (set.Stamps[i].Id == frame.corner) index = i + 1;
            index = (index + offset + count) % count;
            Change(f => f.corner = index == 0 ? "" : set.Stamps[index - 1].Id, "corner");
        }

        void Change(Action<DecoFrame> change, string step = null)
        {
            DecoFrame next = frame.Clone();
            change(next);
            Changed?.Invoke(next, step);
        }
    }
}
