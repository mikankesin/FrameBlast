using System;
using System.Collections.Generic;
using UnityEngine;

namespace FrameBlast.Photography
{
    /// <summary>フォトモードで撮った、思い出の写真。手札には入らず、撃つことも売ることもできない</summary>
    public class MemoryGallery : MonoBehaviour
    {
        [Tooltip("残しておける数。いっぱいになったら、消すまで撮れない")]
        [SerializeField, Min(1)] int capacity = 30;

        readonly List<PhotoPicture> pictures = new List<PhotoPicture>();

        /// <summary>増えた・減った・デコが変わったとき</summary>
        public event Action Changed;

        /// <summary>残してある写真（撮った順）</summary>
        public IReadOnlyList<PhotoPicture> Pictures => pictures;
        public int Capacity => capacity;
        public bool IsFull => pictures.Count >= capacity;

        /// <summary>写真を加える。いっぱいなら加えずに false（絵は、渡した側が片付ける）</summary>
        public bool Add(PhotoPicture picture)
        {
            if (picture == null || IsFull) return false;
            pictures.Add(picture);
            Changed?.Invoke();
            return true;
        }

        public void Remove(PhotoPicture picture)
        {
            if (!pictures.Remove(picture)) return;
            Changed?.Invoke();
            // 表示の更新が終わってから、絵を消す
            picture.Release();
        }

        /// <summary>デコが変わったことを、セーブに知らせる</summary>
        public void NotifyEdited() => Changed?.Invoke();

        /// <summary>セーブしてあった写真に戻す</summary>
        public void Restore(IEnumerable<PhotoPicture> saved)
        {
            foreach (PhotoPicture picture in pictures) picture.Release();
            pictures.Clear();
            pictures.AddRange(saved);
        }

        void OnDestroy()
        {
            foreach (PhotoPicture picture in pictures) picture.Release();
        }
    }
}
