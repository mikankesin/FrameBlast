using System.Collections.Generic;
using FrameBlast.Combat;
using FrameBlast.Gimmicks;
using FrameBlast.Photography;
using FrameBlast.Skills;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>
    /// 手札（PhotoAlbum）の表示。写真が増えた・減った・選び直した・印を付けたときに作り直す。
    /// 技の写真を選んでいるときは技の名前を、印の写真でコンボができるときは、その名前と倍率を出す。
    /// </summary>
    public class PhotoHandView : MonoBehaviour
    {
        [Tooltip("表示する手札")]
        [SerializeField] PhotoAlbum album;
        [Tooltip("写真を撃つ仕組み（コンボの予告に使う）")]
        [SerializeField] PhotoLauncher launcher;
        [Tooltip("技の写真の、技の名前を調べるのに使う")]
        [SerializeField] PlayerSkills skills;
        [Tooltip("写真が使える場所を探す仕組み")]
        [SerializeField] PhotoSpotFinder spots;
        [Tooltip("写真 1 枚のカード")]
        [SerializeField] PhotoCardView cardPrefab;
        [Tooltip("カードを並べる場所（Horizontal Layout Group を付ける）")]
        [SerializeField] HorizontalLayoutGroup container;
        [Tooltip("写真が 1 枚もないときに出すもの")]
        [SerializeField] GameObject emptyHint;
        [Tooltip("印の写真でできるコンボを出す文字。コンボがなければ隠す")]
        [SerializeField] TMP_Text comboLabel;

        readonly List<PhotoCardView> cards = new List<PhotoCardView>();
        readonly List<ComboKind> combos = new List<ComboKind>();
        Photo hiddenPhoto;

        void OnEnable()
        {
            if (album == null) return;
            album.PhotoAdded += OnChanged;
            album.PhotoRemoved += OnChanged;
            album.PhotoEdited += OnChanged;
            album.SelectionChanged += OnChanged;
            album.MarksChanged += Refresh;
            Refresh();
        }

        void OnDisable()
        {
            if (album == null) return;
            album.PhotoAdded -= OnChanged;
            album.PhotoRemoved -= OnChanged;
            album.PhotoEdited -= OnChanged;
            album.SelectionChanged -= OnChanged;
            album.MarksChanged -= Refresh;
        }

        void OnChanged(Photo _) => Refresh();

        void LateUpdate()
        {
            if (spots == null || album == null) return;
            for (int i = 0; i < album.Photos.Count && i < cards.Count; i++)
                cards[i].Answer(spots.IsCalling(album.Photos[i]), spots.FitsAim(album.Photos[i]));
        }

        /// <summary>この写真のカードだけ見えなくする（場所は空けておく）。チェキが飛んでくる間に使う。null で全部見せる</summary>
        public void HideCard(Photo photo)
        {
            hiddenPhoto = photo;
            Refresh();
        }

        /// <summary>この写真を出しているカード。手札になければ false</summary>
        public bool TryGetCard(Photo photo, out PhotoCardView card)
        {
            card = null;
            for (int i = 0; i < album.Photos.Count && i < cards.Count; i++)
            {
                if (album.Photos[i] == photo) card = cards[i];
            }
            return card != null;
        }

        void Refresh()
        {
            IReadOnlyList<Photo> photos = album.Photos;

            while (cards.Count < photos.Count) cards.Add(Instantiate(cardPrefab, container.transform));
            float cardWidth = FitCardWidth(photos.Count);
            for (int i = 0; i < cards.Count; i++)
            {
                bool used = i < photos.Count;
                cards[i].gameObject.SetActive(used);
                if (!used) continue;
                cards[i].SetWidth(cardWidth);
                cards[i].Bind(photos[i], i == album.SelectedIndex, album.MarkOrder(photos[i]));
                cards[i].SetVisible(photos[i] != hiddenPhoto);
            }

            if (emptyHint != null) emptyHint.SetActive(photos.Count == 0);
            RefreshCombo();
        }

        /// <summary>count 枚が横に収まるカードの幅。収まるときは、元の幅のまま</summary>
        float FitCardWidth(int count)
        {
            float width = ((RectTransform)cardPrefab.transform).sizeDelta.x;
            if (count == 0) return width;
            float available = ((RectTransform)container.transform).rect.width - container.spacing * (count - 1);
            return Mathf.Min(width, available / count);
        }

        void RefreshCombo()
        {
            if (comboLabel == null) return;
            Photo selected = album.Selected;
            if (selected != null && selected.IsTechnique)
            {
                comboLabel.gameObject.SetActive(true);
                comboLabel.text = $"技　{SkillLabels.Name(skills.Read(selected))}";
                return;
            }

            float multiplier = launcher != null ? launcher.PreviewCombos(album.Marked, combos) : 1f;
            ElementReaction blend = launcher != null ? launcher.PreviewBlend(album.Marked) : null;
            bool show = combos.Count > 0 || blend != null;
            comboLabel.gameObject.SetActive(show);
            if (!show) return;

            List<string> names = combos.ConvertAll(PhotoLabels.ComboName);
            if (blend != null) names.Add(blend.DisplayName);
            string text = string.Join("＋", names);
            comboLabel.text = combos.Count > 0 ? $"{text}　×{multiplier:0.##}" : text;
        }
    }
}
