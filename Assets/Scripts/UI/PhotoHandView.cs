using System.Collections.Generic;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>手札（PhotoAlbum）の表示。写真が増えた・減った・選び直したときに作り直す</summary>
    public class PhotoHandView : MonoBehaviour
    {
        [Tooltip("表示する手札")]
        [SerializeField] PhotoAlbum album;
        [Tooltip("写真 1 枚のカード")]
        [SerializeField] PhotoCardView cardPrefab;
        [Tooltip("カードを並べる場所（Horizontal Layout Group を付ける）")]
        [SerializeField] RectTransform container;
        [Tooltip("写真が 1 枚もないときに出すもの")]
        [SerializeField] GameObject emptyHint;

        readonly List<PhotoCardView> cards = new List<PhotoCardView>();

        void OnEnable()
        {
            if (album == null) return;
            album.PhotoAdded += OnChanged;
            album.PhotoRemoved += OnChanged;
            album.SelectionChanged += OnChanged;
            Refresh();
        }

        void OnDisable()
        {
            if (album == null) return;
            album.PhotoAdded -= OnChanged;
            album.PhotoRemoved -= OnChanged;
            album.SelectionChanged -= OnChanged;
        }

        void OnChanged(Photo _) => Refresh();

        void Refresh()
        {
            IReadOnlyList<Photo> photos = album.Photos;

            while (cards.Count < photos.Count) cards.Add(Instantiate(cardPrefab, container));
            for (int i = 0; i < cards.Count; i++)
            {
                bool used = i < photos.Count;
                cards[i].gameObject.SetActive(used);
                if (used) cards[i].Bind(photos[i], i == album.SelectedIndex);
            }

            if (emptyHint != null) emptyHint.SetActive(photos.Count == 0);
        }
    }
}
