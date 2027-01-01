using System;
using System.Collections.Generic;
using FrameBlast.Decorations;
using FrameBlast.Equipment;
using FrameBlast.Photography;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>
    /// 写真をデコする画面の中身。左で写真を選び、右のスタンプ・フレーム・ペンで飾る。
    /// 飾った写真は、手札のカードや装備の枠、飛んでいく写真にもそのまま出る。強さや値段は変わらない。
    /// 手札・装備の写真のあとに、フォトモードで撮った思い出の写真も並ぶ。
    /// </summary>
    public class DecoPanel : MonoBehaviour
    {
        const float SmallestStamp = 0.08f, LargestStamp = 1.4f;
        /// <summary>線の点と点の、いちばん短い間（写真の縦を 1 として）</summary>
        const float StrokeStep = 0.006f;
        /// <summary>1 本の線の点の数の上限。超えたら、続きを新しい線にする</summary>
        const int StrokeLimit = 600;

        const string MouseHint = "スタンプは、引っぱって動かせます。角をつまむと、大きさと向きが変わります";
        const string FrameHint = "フレームを選びます。下で、自分のフレームも作れます";
        const string PenHint = "写真の上を、引っぱって書きます";
        const string MoveHint = "スティックか矢印で動かして、決定で置きます";
        const string MovePenHint = "スティックか矢印で動かします。決定を押している間、書けます。キャンセルで終わります";
        const string FullHint = "この写真には、もう置けません";

        /// <summary>右のページ。並び順は tabs と同じ</summary>
        enum Page
        {
            Stamp,
            Frame,
            Pen,
        }

        [Serializable]
        class Tab
        {
            public Button button;
            [Tooltip("開いているときだけ出す目印")]
            public GameObject selectedMark;
            public GameObject page;
        }

        [Header("参照")]
        [SerializeField] PhotoAlbum album;
        [SerializeField] PlayerEquipment equipment;
        [SerializeField] MemoryGallery memories;
        [SerializeField] DecoSet set;
        [Tooltip("この画面を含むメニューのページ")]
        [SerializeField] MenuPages pages;

        [Header("写真")]
        [SerializeField] DecoCellView photoPrefab;
        [SerializeField] RectTransform photoContainer;
        [Tooltip("写真が 1 枚もないときに出すもの")]
        [SerializeField] GameObject emptyNote;
        [Tooltip("写真があるときだけ出すもの（真ん中と右の全部）")]
        [SerializeField] GameObject content;

        [Header("飾るところ")]
        [SerializeField] DecoCanvas canvas;
        [SerializeField] DecoSelectionView selection;
        [Tooltip("マウスを使わずに書くときの、ペンの先")]
        [SerializeField] RectTransform penTip;
        [SerializeField] DecoMover mover;

        [Header("ページ（スタンプ・フレーム・ペンの順）")]
        [SerializeField] Tab[] tabs;
        [SerializeField] DecoStampPage stampPage;
        [SerializeField] DecoFramePage framePage;
        [SerializeField] DecoPenPage penPage;

        [Header("ボタン")]
        [Tooltip("スタンプを選んでいるときだけ押せるボタンのまとまり")]
        [SerializeField] CanvasGroup stampButtons;
        [SerializeField] Button smallerButton;
        [SerializeField] Button largerButton;
        [SerializeField] Button turnLeftButton;
        [SerializeField] Button turnRightButton;
        [SerializeField] Button flipButton;
        [SerializeField] Button removeButton;
        [SerializeField] Button undoButton;
        [SerializeField] Button clearButton;
        [SerializeField] TMP_Text hintLabel;
        [SerializeField] UiSoundSet sounds;

        readonly List<DecoCellView> photoCells = new List<DecoCellView>();
        /// <summary>選べる写真の絵。手札・装備・思い出の順</summary>
        readonly List<PhotoPicture> pictures = new List<PhotoPicture>();
        /// <summary>手札と装備の写真。pictures の始めのほうと、同じ順に並ぶ</summary>
        readonly List<Photo> photos = new List<Photo>();
        DecoEditor editor;
        Page page;
        DecoMark stroke;
        Vector2 grabOffset;
        Vector2 penPoint = new Vector2(0.5f, 0.5f);
        bool isGrabbed;
        bool isChanged;

        /// <summary>キャンセルを、この画面の中で使っているか。その間は、メニューを閉じない</summary>
        public bool UsesCancel => mover.UsesCancel;

        void Awake()
        {
            editor = new DecoEditor(set);
            editor.Changed += OnEdited;
            framePage.Bind(editor);

            for (int i = 0; i < tabs.Length; i++)
            {
                Page target = (Page)i;
                tabs[i].button.onClick.AddListener(() => ShowPage(target));
            }
            stampPage.Chosen += AddStamp;
            penPage.Submitted += () => BeginMoving(true);

            canvas.Pressed += OnPressed;
            canvas.Dragged += OnDragged;
            canvas.Released += OnReleased;
            canvas.Scrolled += amount => Resize(amount > 0f ? 1.08f : 1f / 1.08f);
            selection.Grabbed += editor.EndStep;
            selection.Resized += OnResized;
            selection.RemoveClicked += RemoveSelected;

            mover.Moved += OnMoved;
            mover.PenChanged += OnPenChanged;
            mover.Ended += OnMoverEnded;

            smallerButton.onClick.AddListener(() => Resize(1f / 1.15f));
            largerButton.onClick.AddListener(() => Resize(1.15f));
            turnLeftButton.onClick.AddListener(() => Turn(15f));
            turnRightButton.onClick.AddListener(() => Turn(-15f));
            flipButton.onClick.AddListener(Flip);
            removeButton.onClick.AddListener(RemoveSelected);
            undoButton.onClick.AddListener(editor.Undo);
            clearButton.onClick.AddListener(editor.Clear);
        }

        void OnEnable()
        {
            CollectPhotos();
            int first = Mathf.Max(0, photos.IndexOf(album.Selected));
            ShowPage(page);
            OpenPhoto(pictures.Count > 0 ? pictures[first] : null);
            GameObject focus = pictures.Count > 0 ? photoCells[first].gameObject : null;
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(focus);
        }

        void OnDisable()
        {
            FinishStroke();
            isGrabbed = false;
            pages.IsLocked = false;
            NotifyChanged();
        }

        void Update() => pages.IsLocked = mover.IsMoving || isGrabbed || stroke != null;

        void CollectPhotos()
        {
            photos.Clear();
            photos.AddRange(album.Photos);
            int hand = photos.Count;
            for (int i = 0; i < equipment.PhotoSlotCount; i++) if (equipment.PhotoAt(i) != null) photos.Add(equipment.PhotoAt(i));
            pictures.Clear();
            pictures.AddRange(photos.ConvertAll(photo => photo.Picture));
            pictures.AddRange(memories.Pictures);

            while (photoCells.Count < pictures.Count)
            {
                int index = photoCells.Count;
                DecoCellView cell = Instantiate(photoPrefab, photoContainer);
                cell.Chosen += _ => OpenPhoto(pictures[index]);
                photoCells.Add(cell);
            }
            for (int i = 0; i < photoCells.Count; i++)
            {
                photoCells[i].gameObject.SetActive(i < pictures.Count);
                photoCells[i].SetBadge(i >= hand && i < photos.Count);
            }
            emptyNote.SetActive(pictures.Count == 0);
            content.SetActive(pictures.Count > 0);
        }

        void OpenPhoto(PhotoPicture picture)
        {
            mover.End();
            NotifyChanged();
            editor.Open(picture);
            isChanged = false;
        }

        /// <summary>変えた写真を、手札の表示とセーブに知らせる</summary>
        void NotifyChanged()
        {
            if (isChanged && editor.Picture != null)
            {
                Photo photo = photos.Find(p => p.Picture == editor.Picture);
                if (photo != null) album.NotifyEdited(photo);
                else memories.NotifyEdited();
            }
            isChanged = false;
        }

        void ShowPage(Page next)
        {
            mover.End();
            page = next;
            for (int i = 0; i < tabs.Length; i++) if (i != (int)next) tabs[i].page.SetActive(false);
            tabs[(int)next].page.SetActive(true);
            for (int i = 0; i < tabs.Length; i++) tabs[i].selectedMark.SetActive(i == (int)next);
            Refresh();
        }

        void OnEdited()
        {
            isChanged = true;
            Refresh();
        }

        void Refresh()
        {
            for (int i = 0; i < pictures.Count; i++)
            {
                PhotoPictureFitter.Show(photoCells[i].Picture, pictures[i]?.Image);
                photoCells[i].SetSelected(pictures[i] != null && pictures[i] == editor.Picture);
            }
            canvas.Show(editor.Picture?.Image);
            DecoMark selected = page != Page.Pen ? editor.Selected : null;
            selection.Show(selected, selected != null ? set.FindStamp(selected.stamp) : null);
            stampButtons.gameObject.SetActive(page != Page.Pen);
            stampButtons.interactable = selected != null;
            stampButtons.alpha = selected != null ? 1f : 0.35f;
            undoButton.interactable = editor.CanUndo;
            clearButton.interactable = !editor.Current.IsEmpty;
            penTip.gameObject.SetActive(mover.IsMoving && page == Page.Pen);
            penTip.anchoredPosition = canvas.ToLocal(penPoint);
            framePage.Refresh();
            hintLabel.text = FindHint();
        }

        string FindHint()
        {
            switch (page)
            {
                case Page.Frame: return FrameHint;
                case Page.Pen: return mover.IsMoving ? MovePenHint : PenHint;
                default: return mover.IsMoving ? MoveHint : MouseHint;
            }
        }

        void AddStamp(string id, bool bySubmit)
        {
            if (editor.Picture == null || IsFull()) return;
            // 続けて押しても重ならないように、少しずつずらす
            int same = editor.Current.marks.Count % 5;
            editor.Add(new DecoMark { stamp = id, position = new Vector2(0.5f + (same - 2) * 0.035f, 0.5f - (same - 2) * 0.05f) });
            if (bySubmit) BeginMoving(false);
        }

        bool IsFull()
        {
            if (!editor.IsFull) return false;
            sounds.Play(UiSound.Error);
            hintLabel.text = FullHint;
            return true;
        }

        void OnPressed(Vector2 point)
        {
            mover.End();
            if (page == Page.Pen)
            {
                StartStroke(point);
                return;
            }
            DecoMark hit = FindStamp(point);
            editor.Select(hit);
            isGrabbed = hit != null;
            if (hit == null) return;
            grabOffset = hit.position - point;
        }

        void OnDragged(Vector2 point)
        {
            if (stroke != null) ExtendStroke(point);
            else if (isGrabbed) MoveSelected(point + grabOffset);
        }

        void OnReleased()
        {
            FinishStroke();
            isGrabbed = false;
            editor.EndStep();
        }

        /// <summary>point にある、いちばん上のスタンプ。なければ null</summary>
        DecoMark FindStamp(Vector2 point)
        {
            Vector2 local = canvas.ToLocal(point);
            // 選んでいるものは、重なっていても選んだままにする
            if (editor.Selected != null && Hits(editor.Selected, local)) return editor.Selected;
            List<DecoMark> marks = editor.Current.marks;
            for (int i = marks.Count - 1; i >= 0; i--) if (!marks[i].IsStroke && Hits(marks[i], local)) return marks[i];
            return null;
        }

        bool Hits(DecoMark mark, Vector2 local)
        {
            Texture texture = set.FindStamp(mark.stamp);
            return texture != null && canvas.Hits(mark, texture, local);
        }

        void MoveSelected(Vector2 position)
        {
            editor.Begin("move");
            ChangeStamp(m => m.position = Clamp(position));
        }

        void OnResized(float size, float angle)
        {
            editor.Begin("resize");
            ChangeStamp(m =>
            {
                m.size = size;
                m.angle = angle;
            });
        }

        void Resize(float scale)
        {
            if (page == Page.Pen || editor.Selected == null) return;
            editor.Begin("size");
            ChangeStamp(m => m.size *= scale);
        }

        void Turn(float angle)
        {
            if (editor.Selected == null) return;
            editor.Begin("turn");
            ChangeStamp(m => m.angle += angle);
        }

        void Flip()
        {
            if (editor.Selected == null) return;
            editor.Begin();
            ChangeStamp(m => m.flipped = !m.flipped);
        }

        void ChangeStamp(Action<DecoMark> change)
        {
            if (editor.Selected == null) return;
            change(editor.Selected);
            editor.Selected.size = Mathf.Clamp(editor.Selected.size, SmallestStamp, LargestStamp);
            editor.Selected.angle = Mathf.Repeat(editor.Selected.angle + 180f, 360f) - 180f;
            editor.Apply();
        }

        void RemoveSelected()
        {
            editor.RemoveSelected();
            // 押したボタンが使えなくなるので、ゲームパッドで続けられるように選び直す
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(tabs[(int)page].button.gameObject);
        }

        void StartStroke(Vector2 point)
        {
            if (editor.Picture == null || IsFull()) return;
            stroke = new DecoMark { color = penPage.Color, width = penPage.Width };
            stroke.points.Add(Clamp(point));
            editor.Add(stroke);
        }

        void ExtendStroke(Vector2 point)
        {
            point = Clamp(point);
            Vector2 last = stroke.points[stroke.points.Count - 1];
            Vector2 offset = new Vector2((point.x - last.x) * DecoPainter.Aspect, point.y - last.y);
            if (offset.magnitude < StrokeStep) return;
            if (stroke.points.Count >= StrokeLimit)
            {
                stroke = null;
                StartStroke(last);
                if (stroke == null) return;
            }
            stroke.points.Add(point);
            editor.Apply();
        }

        void FinishStroke() => stroke = null;

        static Vector2 Clamp(Vector2 point) => new Vector2(Mathf.Clamp01(point.x), Mathf.Clamp01(point.y));

        void BeginMoving(bool draws)
        {
            if (editor.Picture == null) return;
            editor.EndStep();
            mover.Begin(draws);
            Refresh();
        }

        void OnMoved(Vector2 move)
        {
            Vector2 offset = new Vector2(move.x / DecoPainter.Aspect, move.y);
            if (page != Page.Pen)
            {
                if (editor.Selected != null) MoveSelected(editor.Selected.position + offset);
                return;
            }
            penPoint = Clamp(penPoint + offset);
            if (stroke != null) ExtendStroke(penPoint);
            penTip.anchoredPosition = canvas.ToLocal(penPoint);
        }

        void OnPenChanged(bool down)
        {
            if (down) StartStroke(penPoint);
            else FinishStroke();
        }

        void OnMoverEnded()
        {
            editor.EndStep();
            if (isActiveAndEnabled) Refresh();
        }
    }
}
