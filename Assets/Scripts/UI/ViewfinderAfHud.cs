using System.Collections.Generic;
using DG.Tweening;
using FrameBlast.Bestiary;
using FrameBlast.Combat;
using FrameBlast.Photography;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>
    /// ファインダーの AF 枠。今撮ったら主役になる相手を、四隅の枠で囲む。
    /// ・枠の色で、写りの良さを見せる
    /// ・枠のそばに、名前・部位・向き・写りの良さを 1 行で出す
    /// ・攻撃している瞬間は、枠の色を変えて、技の写真になることを知らせる
    /// ・図鑑のまだ埋まっていない条件に合うなら、それも出す
    /// ・印を付けた写真と合わせてコンボになるなら、先に知らせる
    /// 何が写るかは PhotoFocus が間をあけて調べ、枠の位置だけ毎フレーム追う。画面いっぱいの RectTransform に付ける。
    /// </summary>
    [DefaultExecutionOrder(1100)]
    public class ViewfinderAfHud : MonoBehaviour
    {
        [SerializeField] PhotoFocus focus;
        [SerializeField] PhotoCamera photoCamera;
        [SerializeField] PhotoAlbum album;
        [SerializeField] PhotoLauncher launcher;
        [SerializeField] MonsterLog book;

        [Header("枠")]
        [SerializeField] CanvasGroup group;
        [SerializeField] RectTransform frame;
        [SerializeField] Image[] corners;
        [Tooltip("相手を追う速さ。小さいほど、遅れてなめらかに追う")]
        [SerializeField, Min(1f)] float followSpeed = 22f;
        [Tooltip("相手との間に空けるすき間（画面の割合）")]
        [SerializeField, Range(0f, 0.05f)] float padding = 0.008f;
        [Tooltip("枠のいちばん小さい大きさ（画面の縦の割合）")]
        [SerializeField, Range(0f, 0.3f)] float minSize = 0.06f;
        [Tooltip("相手が替わった瞬間の枠の大きさ。ここから 1 に縮む")]
        [SerializeField, Min(1f)] float lockScale = 1.15f;
        [SerializeField, Min(0.01f)] float lockTime = 0.16f;
        [SerializeField, Min(0.01f)] float fadeTime = 0.08f;

        [Header("写りの良さの色")]
        [SerializeField] Color lowColor = new Color(1f, 1f, 1f, 0.55f);
        [SerializeField] Color middleColor = new Color(0.35f, 0.95f, 0.8f, 0.95f);
        [SerializeField] Color highColor = new Color(1f, 0.8f, 0.3f, 1f);

        [Header("技の写真になる瞬間")]
        [SerializeField] Color techniqueColor = new Color(1f, 0.45f, 0.12f, 1f);
        [Tooltip("なった瞬間の枠の大きさ。ここから 1 に縮む")]
        [SerializeField, Min(1f)] float techniqueScale = 1.35f;
        [Tooltip("説明の後ろに足す言葉")]
        [SerializeField] string techniqueMark = "　<color=#FF8A3C>◆技</color>";

        [Header("説明")]
        [SerializeField] RectTransform tag;
        [SerializeField] TMP_Text tagLabel;
        [Tooltip("これより下には、説明を出さない（手札と重なるため。画面の割合）")]
        [SerializeField, Range(0f, 0.5f)] float tagBottom = 0.24f;

        [Tooltip("図鑑の条件に合うときに、説明の後ろに足す言葉")]
        [SerializeField] string bookMark = "　<color=#F1D58B>◆図鑑</color>";

        [Tooltip("付けているカメラスキルが働くときに、説明の後ろに足す言葉の色")]
        [SerializeField] Color passiveColor = new Color(0.56f, 0.89f, 1f);

        [Header("コンボの予告")]
        [SerializeField] RectTransform combo;
        [SerializeField] TMP_Text comboLabel;

        readonly List<Photo> candidate = new List<Photo>();
        readonly List<ComboKind> before = new List<ComboKind>();
        readonly List<ComboKind> after = new List<ComboKind>();
        PhotoSubject shown;
        Rect rect;
        Tween lockTween;
        IPhotoPassive passive;
        bool wasTechnique;

        void Awake() => passive = photoCamera.GetComponent<IPhotoPassive>();

        void OnEnable()
        {
            focus.SubjectChanged += OnSubjectChanged;
            focus.Refreshed += OnRefreshed;
            group.alpha = 0f;
            shown = null;
            combo.gameObject.SetActive(false);
        }

        void OnDisable()
        {
            focus.SubjectChanged -= OnSubjectChanged;
            focus.Refreshed -= OnRefreshed;
            lockTween?.Kill();
        }

        void OnSubjectChanged() => Snap(lockScale);

        /// <summary>枠を一瞬大きくして、縮める</summary>
        void Snap(float scale)
        {
            lockTween?.Kill();
            frame.localScale = Vector3.one * scale;
            lockTween = frame.DOScale(1f, lockTime).SetEase(Ease.OutQuad).SetUpdate(true).SetLink(gameObject);
        }

        void OnRefreshed()
        {
            PhotoPreview preview = focus.Preview;
            if (preview.IsTechnique && !wasTechnique) Snap(techniqueScale);
            wasTechnique = preview.IsTechnique;
            string note = passive?.FinderNote(preview);
            tagLabel.text = PhotoLabels.FocusTag(preview) + (preview.IsTechnique ? techniqueMark : "") + (book.WouldFill(preview) ? bookMark : "")
                + (note != null ? $"　<color=#{ColorUtility.ToHtmlStringRGB(passiveColor)}>◆{note}</color>" : "");
            string names = FindNewCombos();
            combo.gameObject.SetActive(names != null);
            if (names != null) comboLabel.text = names;
        }

        /// <summary>この 1 枚に印を付け足すとできるコンボの名前。なければ null</summary>
        string FindNewCombos()
        {
            IReadOnlyList<Photo> marked = album.Marked;
            if (marked.Count == 0 || marked.Count >= album.MarkLimit) return null;

            candidate.Clear();
            candidate.AddRange(marked);
            launcher.PreviewCombos(candidate, before);
            ElementReaction blendBefore = launcher.PreviewBlend(candidate);
            candidate.Add(focus.Preview.ToPhoto(0f));
            launcher.PreviewCombos(candidate, after);
            after.RemoveAll(before.Contains);
            List<string> names = after.ConvertAll(PhotoLabels.ComboName);
            ElementReaction blend = launcher.PreviewBlend(candidate);
            if (blend != null && blend != blendBefore) names.Add(blend.DisplayName);
            return names.Count > 0 ? string.Join("＋", names) + "！" : null;
        }

        void LateUpdate()
        {
            float dt = Time.unscaledDeltaTime;
            bool visible = focus.HasSubject && Track(focus.Preview.Subject, dt);
            group.alpha = Mathf.MoveTowards(group.alpha, visible ? 1f : 0f, dt / fadeTime);
            if (!visible) shown = null;
        }

        /// <summary>枠を相手に合わせる。写っていなければ false</summary>
        bool Track(PhotoSubject subject, float dt)
        {
            if (!PhotoAnalyzer.TryGetOutlineRect(photoCamera.ViewCamera, subject, out Rect target)) return false;
            target = Pad(target);

            // 消えていたところからは、その場にすぐ出す。別の相手に替わったときは、すべるように移る
            bool appearing = shown == null && group.alpha <= 0f;
            float t = appearing ? 1f : 1f - Mathf.Exp(-followSpeed * dt);
            rect = Rect.MinMaxRect(
                Mathf.Lerp(rect.xMin, target.xMin, t), Mathf.Lerp(rect.yMin, target.yMin, t),
                Mathf.Lerp(rect.xMax, target.xMax, t), Mathf.Lerp(rect.yMax, target.yMax, t));
            shown = subject;

            frame.anchorMin = rect.min;
            frame.anchorMax = rect.max;
            frame.offsetMin = frame.offsetMax = Vector2.zero;
            PlaceTag();
            PlaceCombo();

            Color color = Color.Lerp(corners[0].color, focus.Preview.IsTechnique ? techniqueColor : ColorOf(focus.Rank), appearing ? 1f : 1f - Mathf.Exp(-14f * dt));
            foreach (Image corner in corners) corner.color = color;
            tagLabel.color = new Color(color.r, color.g, color.b, 1f);
            return true;
        }

        Rect Pad(Rect target)
        {
            float aspect = photoCamera.ViewCamera.aspect;
            Vector2 half = new Vector2(
                Mathf.Max(target.width * 0.5f + padding / aspect, minSize * 0.5f / aspect),
                Mathf.Max(target.height * 0.5f + padding, minSize * 0.5f));
            const float edge = 0.015f;
            return Rect.MinMaxRect(
                Mathf.Max(target.center.x - half.x, edge / aspect), Mathf.Max(target.center.y - half.y, edge),
                Mathf.Min(target.center.x + half.x, 1f - edge / aspect), Mathf.Min(target.center.y + half.y, 1f - edge));
        }

        /// <summary>説明は枠の下。手札と重なるなら、枠の中の下の方に出す</summary>
        void PlaceTag()
        {
            tag.anchorMin = tag.anchorMax = new Vector2(Mathf.Clamp(rect.center.x, 0.16f, 0.84f), Mathf.Max(rect.yMin, tagBottom));
        }

        /// <summary>コンボの予告は枠の右上。画面からはみ出すなら、枠の内側に寄せる</summary>
        void PlaceCombo()
        {
            const float right = 0.84f;
            bool inside = rect.xMax > right;
            combo.anchorMin = combo.anchorMax = new Vector2(rect.xMax, Mathf.Min(rect.yMax, 0.86f));
            combo.pivot = new Vector2(inside ? 1f : 0f, 1f);
            combo.anchoredPosition = new Vector2(inside ? -14f : 14f, 0f);
        }

        Color ColorOf(QualityRank rank)
        {
            switch (rank)
            {
                case QualityRank.High: return highColor;
                case QualityRank.Middle: return middleColor;
                default: return lowColor;
            }
        }
    }
}
