using System;
using System.Collections.Generic;
using UnityEngine;

namespace FrameBlast.Photography
{
    /// <summary>
    /// 撮った写真を持っておく場所（手札）。
    /// 写真を撃つ仕組みや UI は、ここから写真を取り出したり、増減の通知を受け取ったりする。
    /// </summary>
    public class PhotoAlbum : MonoBehaviour
    {
        [Tooltip("持てる写真の数。いっぱいのときに撮ると、いちばん古い写真が押し出される")]
        [SerializeField, Min(1)] int capacity = 10;

        readonly List<Photo> photos = new List<Photo>();

        /// <summary>写真が増えたとき</summary>
        public event Action<Photo> PhotoAdded;
        /// <summary>写真がなくなったとき（使った・押し出された）</summary>
        public event Action<Photo> PhotoRemoved;

        public IReadOnlyList<Photo> Photos => photos;
        public int Capacity => capacity;

        public void Add(Photo photo)
        {
            if (photo == null) return;
            while (photos.Count >= capacity) RemoveAt(0);
            photos.Add(photo);
            PhotoAdded?.Invoke(photo);
        }

        /// <summary>写真を使う（手札から取り除く）。持っていなければ false</summary>
        public bool Remove(Photo photo)
        {
            int index = photos.IndexOf(photo);
            if (index < 0) return false;
            RemoveAt(index);
            return true;
        }

        void RemoveAt(int index)
        {
            Photo photo = photos[index];
            photos.RemoveAt(index);
            PhotoRemoved?.Invoke(photo);
        }
    }
}
