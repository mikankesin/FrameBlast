using System;
using System.Collections.Generic;
using FrameBlast.Equipment;
using UnityEngine;

namespace FrameBlast.Photography
{
    /// <summary>
    /// 撮った写真を持っておく場所（手札）。
    /// ・写真を 1 枚選んでおき、撃つときはその写真を使う。撮ったばかりの写真が選ばれる
    /// ・何枚かに印を付けておくと、印の写真をまとめて撃てる（構図のコンボ用）。印は付けた順に並ぶ
    /// ・写真を撃つ仕組みや UI は、ここから写真を取り出したり、増減の通知を受け取ったりする
    /// </summary>
    public class PhotoAlbum : MonoBehaviour
    {
        [Tooltip("持てる写真の数。いっぱいのときに撮ると、いちばん古い写真が押し出される")]
        [SerializeField, Min(1)] int capacity = 5;
        [Tooltip("まとめて撃つために印を付けられる写真の数")]
        [SerializeField, Min(1)] int markLimit = 5;

        readonly List<Photo> photos = new List<Photo>();
        readonly List<Photo> marked = new List<Photo>();
        PlayerStats stats;
        int selectedIndex = -1;

        /// <summary>写真が増えたとき</summary>
        public event Action<Photo> PhotoAdded;
        /// <summary>写真がなくなったとき（使った・押し出された）</summary>
        public event Action<Photo> PhotoRemoved;
        /// <summary>写真の中身が変わったとき（デコ・合成。装備している写真も含む）</summary>
        public event Action<Photo> PhotoEdited;
        /// <summary>選んでいる写真が変わったとき（何も持っていなければ null）</summary>
        public event Action<Photo> SelectionChanged;
        /// <summary>印の付いた写真が変わったとき</summary>
        public event Action MarksChanged;

        public IReadOnlyList<Photo> Photos => photos;
        /// <summary>印の付いた写真（付けた順）</summary>
        public IReadOnlyList<Photo> Marked => marked;
        /// <summary>今持てる写真の数（装備の効果を含む）</summary>
        public int Capacity => stats != null ? CapacityWith(stats.Current) : capacity;
        public bool IsFull => photos.Count >= Capacity;
        public int MarkLimit => markLimit;
        public int SelectedIndex => selectedIndex;
        /// <summary>選んでいる写真。何も持っていなければ null</summary>
        public Photo Selected => selectedIndex >= 0 && selectedIndex < photos.Count ? photos[selectedIndex] : null;

        void Awake()
        {
            stats = GetComponent<PlayerStats>();
        }

        /// <summary>sheet の能力のときに持てる写真の数</summary>
        public int CapacityWith(StatSheet sheet) => Mathf.Max(1, capacity + Mathf.RoundToInt(sheet.Get(PlayerStat.HandCapacity)));

        public void Add(Photo photo)
        {
            if (photo == null) return;
            while (IsFull) RemoveAt(0, true);
            photos.Add(photo);
            PhotoAdded?.Invoke(photo);
            Select(photos.Count - 1);
        }

        /// <summary>セーブしてあった手札に戻す。今の手札はなくなる</summary>
        public void Restore(List<Photo> saved, int selected)
        {
            foreach (Photo photo in photos) photo.ReleaseImage();
            photos.Clear();
            ClearMarks();
            photos.AddRange(saved);
            selectedIndex = -2;
            Select(selected);
        }

        /// <summary>写真を使う（手札から取り除く）。持っていなければ false</summary>
        public bool Remove(Photo photo) => Remove(photo, true);

        /// <summary>写真を絵が付いたまま手札から取り出す（装備するときなど）。絵を消すのは、受け取った側の役目になる</summary>
        public bool Take(Photo photo) => Remove(photo, false);

        bool Remove(Photo photo, bool releaseImage)
        {
            int index = photos.IndexOf(photo);
            if (index < 0) return false;
            RemoveAt(index, releaseImage);
            return true;
        }

        /// <summary>手札にある、技の写真の数</summary>
        public int TechniqueCount => photos.FindAll(photo => photo.IsTechnique).Count;

        /// <summary>写真の中身が変わったことを、表示やセーブに知らせる（デコの画面と、作業台の合成から）</summary>
        public void NotifyEdited(Photo photo) => PhotoEdited?.Invoke(photo);

        /// <summary>選ぶ写真を、となりに動かす（端まで行ったら反対の端へ）</summary>
        public void SelectOffset(int offset)
        {
            if (photos.Count == 0) return;
            int next = ((selectedIndex + offset) % photos.Count + photos.Count) % photos.Count;
            Select(next);
        }

        public void Select(int index)
        {
            int clamped = photos.Count == 0 ? -1 : Mathf.Clamp(index, 0, photos.Count - 1);
            if (clamped == selectedIndex) return;
            selectedIndex = clamped;
            SelectionChanged?.Invoke(Selected);
        }

        /// <summary>印を付けた順番（0 から）。付いていなければ -1</summary>
        public int MarkOrder(Photo photo) => marked.IndexOf(photo);

        /// <summary>選んでいる写真の印を付けたり外したりする。上限に達していたら付けない。技の写真は 1 枚で使うので、付けられない</summary>
        public void ToggleMarkSelected()
        {
            Photo photo = Selected;
            if (photo == null || photo.IsTechnique) return;
            if (!marked.Remove(photo))
            {
                if (marked.Count >= markLimit) return;
                marked.Add(photo);
            }
            MarksChanged?.Invoke();
        }

        public void ClearMarks()
        {
            if (marked.Count == 0) return;
            marked.Clear();
            MarksChanged?.Invoke();
        }

        void RemoveAt(int index, bool releaseImage)
        {
            Photo photo = photos[index];
            photos.RemoveAt(index);
            if (marked.Remove(photo)) MarksChanged?.Invoke();
            PhotoRemoved?.Invoke(photo);

            // 選んでいた写真より前が消えたら、同じ写真を指したままにする。選んでいた写真が消えたら、となりを選ぶ
            int next = index < selectedIndex ? selectedIndex - 1 : selectedIndex;
            selectedIndex = -2;
            Select(next);

            // 表示の更新が終わってから、絵を消す
            if (releaseImage) photo.ReleaseImage();
        }

        void OnDestroy()
        {
            foreach (Photo photo in photos) photo.ReleaseImage();
        }
    }
}
