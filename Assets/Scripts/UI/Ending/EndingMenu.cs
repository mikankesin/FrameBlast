using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using FrameBlast.Dungeons;
using FrameBlast.Equipment;
using FrameBlast.Gimmicks;
using FrameBlast.Photography;
using FrameBlast.Saving;
using FrameBlast.Story;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>
    /// 終わりの画面。最後のヌシを倒すと、旅の途中で撮った写真（思い出と、手札と、装備している写真）がアルバムのように並び、
    /// 言葉が 1 つずつ出る。最後まで見ると、セーブしてワールドに戻る。
    /// </summary>
    public class EndingMenu : GameMenu
    {
        const string FailedNote = "セーブできませんでした。もう一度押すと、セーブしないで戻ります";

        [Header("始まり")]
        [Tooltip("入ったら、終わりの画面を出すスイッチ")]
        [SerializeField] GimmickSwitch goal;
        [Tooltip("倒したら見せる、物語の場面。見終わってから、この画面を出す")]
        [SerializeField] EndingMovie movie;
        [Tooltip("movie が空のとき、倒してから画面を出すまでの時間（秒）。ヌシが割れるところを見せる")]
        [SerializeField, Min(0f)] float delay = 6f;
        [SerializeField, Min(0.05f)] float fadeTime = 1.6f;
        [SerializeField] CanvasGroup group;

        [Header("写真")]
        [SerializeField] PhotoAlbum album;
        [SerializeField] PlayerEquipment equipment;
        [SerializeField] MemoryGallery memories;
        [Tooltip("写真を貼る場所。写真が足りなければ、余った場所は空ける")]
        [SerializeField] RawImage[] pictures = new RawImage[0];
        [Tooltip("写真を 1 枚貼るのにかける時間（秒）")]
        [SerializeField, Min(0.05f)] float photoTime = 0.7f;

        [Header("言葉")]
        [SerializeField] TMP_Text lineLabel;
        [SerializeField, TextArea(2, 3)] string[] lines = new string[0];
        [Tooltip("1 つの言葉を出しておく時間（秒）。押すと、早く次へ進む")]
        [SerializeField, Min(0.5f)] float lineTime = 5f;
        [SerializeField, Min(0.05f)] float lineFadeTime = 0.8f;
        [Tooltip("画面全体の、押すと次の言葉へ進むところ")]
        [SerializeField] Button nextButton;

        [Header("戻る")]
        [SerializeField] CanvasGroup returnGroup;
        [SerializeField] Button returnButton;
        [SerializeField] TMP_Text noteLabel;
        [SerializeField] DungeonList dungeons;
        [SerializeField] LoadingScreen loadingScreenPrefab;

        bool skips;
        bool hasWarned;
        bool isLeaving;

        protected override void Awake()
        {
            base.Awake();
            nextButton.onClick.AddListener(() => skips = true);
            returnButton.onClick.AddListener(Leave);
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            goal.Changed += OnGoalChanged;
        }

        protected override void OnDisable()
        {
            goal.Changed -= OnGoalChanged;
            base.OnDisable();
        }

        void OnGoalChanged(GimmickSwitch goalSwitch)
        {
            if (goalSwitch.IsOn) StartCoroutine(Show());
        }

        IEnumerator Show()
        {
            if (movie == null) yield return new WaitForSeconds(delay);
            else
            {
                movie.Play();
                while (movie.IsPlaying) yield return null;
            }
            // ほかのメニューを開いていたら、閉じるまで待つ
            while (!CanOpen) yield return null;

            Open();
            foreach (RawImage picture in pictures) picture.transform.parent.gameObject.SetActive(false);
            lineLabel.alpha = 0f;
            noteLabel.text = "";
            returnGroup.alpha = 0f;
            returnGroup.interactable = returnGroup.blocksRaycasts = false;
            Select(nextButton);
            group.alpha = 0f;
            yield return group.DOFade(1f, fadeTime).SetUpdate(true).WaitForCompletion();

            StartCoroutine(ShowPhotos());
            foreach (string line in lines)
            {
                skips = false;
                lineLabel.text = line;
                yield return lineLabel.DOFade(1f, lineFadeTime).SetUpdate(true).WaitForCompletion();
                for (float left = lineTime; left > 0f && !skips; left -= Time.unscaledDeltaTime) yield return null;
                if (line == lines[lines.Length - 1]) break;
                yield return lineLabel.DOFade(0f, lineFadeTime * 0.6f).SetUpdate(true).WaitForCompletion();
            }

            nextButton.gameObject.SetActive(false);
            returnGroup.interactable = returnGroup.blocksRaycasts = true;
            returnGroup.DOFade(1f, lineFadeTime).SetUpdate(true).SetLink(gameObject);
            Select(returnButton);
        }

        IEnumerator ShowPhotos()
        {
            List<Texture> images = CollectImages();
            for (int i = 0; i < images.Count && i < pictures.Length; i++)
            {
                RectTransform sheet = (RectTransform)pictures[i].transform.parent;
                sheet.gameObject.SetActive(true);
                PhotoPictureFitter.Show(pictures[i], images[i]);
                sheet.localScale = Vector3.one * 1.12f;
                sheet.DOScale(1f, photoTime).SetEase(Ease.OutCubic).SetUpdate(true).SetLink(sheet.gameObject);
                CanvasGroup sheetGroup = sheet.GetComponent<CanvasGroup>();
                sheetGroup.alpha = 0f;
                sheetGroup.DOFade(1f, photoTime).SetUpdate(true).SetLink(sheet.gameObject);
                sounds.Play(UiSound.Page);
                yield return new WaitForSecondsRealtime(photoTime);
            }
        }

        List<Texture> CollectImages()
        {
            List<Texture> images = new List<Texture>();
            // フォトモードで残した写真を先に、新しいものから貼る
            for (int i = memories.Pictures.Count - 1; i >= 0; i--) if (memories.Pictures[i].Image != null) images.Add(memories.Pictures[i].Image);
            for (int i = 0; i < equipment.PhotoSlotCount; i++)
            {
                Photo equipped = equipment.PhotoAt(i);
                if (equipped != null && equipped.Image != null) images.Add(equipped.Image);
            }
            foreach (Photo photo in album.Photos) if (photo.Image != null) images.Add(photo.Image);
            return images;
        }

        void Leave()
        {
            if (isLeaving) return;
            if (GameSaver.Current != null && !GameSaver.Current.Finish() && !hasWarned)
            {
                hasWarned = true;
                noteLabel.text = FailedNote;
                sounds.Play(UiSound.Error);
                return;
            }
            isLeaving = true;
            returnGroup.interactable = false;
            sounds.Play(UiSound.Start);
            GameSaver.ContinueQuietly();
            Instantiate(loadingScreenPrefab).Load(dungeons.WorldScene);
        }

        static void Select(Button button)
        {
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(button.gameObject);
        }

        void LateUpdate()
        {
            if (IsOpen) KeepPlayerStopped();
        }
    }
}
