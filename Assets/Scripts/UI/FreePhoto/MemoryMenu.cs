using System.Collections;
using System.Collections.Generic;
using FrameBlast.Photography;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>思い出の画面。フォトモードで撮った写真を、大きく見たり、消したりする。飾るのは、手札と同じデコの画面でできる</summary>
    public class MemoryMenu : GameMenu
    {
        const string DeleteLabel = "消す";
        const string ConfirmLabel = "もう一度押すと消えます";

        [Header("写真")]
        [SerializeField] MemoryGallery gallery;
        [SerializeField] RectTransform list;
        [SerializeField] MemoryCellView cellPrefab;
        [SerializeField] TMP_Text countLabel;

        [Header("選んでいる写真")]
        [Tooltip("写真があるときだけ出すもの")]
        [SerializeField] GameObject detail;
        [SerializeField] RawImage large;
        [SerializeField] Button deleteButton;
        [SerializeField] TMP_Text deleteLabel;
        [Tooltip("写真が 1 枚もないときに出すもの")]
        [SerializeField] GameObject emptyNote;

        readonly List<MemoryCellView> cells = new List<MemoryCellView>();
        MemoryCellView shown;
        bool isConfirming;

        protected override void Awake()
        {
            base.Awake();
            deleteButton.onClick.AddListener(Delete);
        }

        void LateUpdate()
        {
            if (!IsOpen) return;
            if (CancelPressed)
            {
                Close();
                return;
            }
            KeepPlayerStopped();
            if (isConfirming && EventSystem.current.currentSelectedGameObject != deleteButton.gameObject) SetConfirming(false);
        }

        /// <summary>ほかのメニューを閉じたあとに開く（ポーズから）</summary>
        public void OpenAfterClose() => StartCoroutine(OpenNextFrame());

        IEnumerator OpenNextFrame()
        {
            yield return null;
            if (!CanOpen) yield break;
            Open();
            // 撮ったばかりの写真から見せる
            Refresh(gallery.Pictures.Count - 1);
        }

        /// <summary>一覧を作り直して、focus 番目を大きく出す</summary>
        void Refresh(int focus)
        {
            while (cells.Count < gallery.Pictures.Count)
            {
                MemoryCellView cell = Instantiate(cellPrefab, list);
                cell.Focused += Show;
                cells.Add(cell);
            }
            for (int i = 0; i < cells.Count; i++)
            {
                bool used = i < gallery.Pictures.Count;
                cells[i].gameObject.SetActive(used);
                if (used) cells[i].Show(gallery.Pictures[i]);
            }
            bool any = gallery.Pictures.Count > 0;
            emptyNote.SetActive(!any);
            detail.SetActive(any);
            countLabel.text = $"{gallery.Pictures.Count} / {gallery.Capacity}";
            SetConfirming(false);
            if (any) cells[Mathf.Clamp(focus, 0, gallery.Pictures.Count - 1)].Select();
        }

        void Show(MemoryCellView cell)
        {
            if (shown != null) shown.SetSelected(false);
            shown = cell;
            shown.SetSelected(true);
            PhotoPictureFitter.Show(large, cell.Picture.Image);
        }

        void Delete()
        {
            if (!isConfirming)
            {
                SetConfirming(true);
                return;
            }
            int index = cells.IndexOf(shown);
            gallery.Remove(shown.Picture);
            sounds.Play(UiSound.Unequip);
            Refresh(index);
        }

        void SetConfirming(bool confirming)
        {
            isConfirming = confirming;
            deleteLabel.text = confirming ? ConfirmLabel : DeleteLabel;
        }
    }
}
