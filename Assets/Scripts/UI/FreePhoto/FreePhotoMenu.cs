using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using FrameBlast.Audio;
using FrameBlast.Enemies;
using FrameBlast.Photography;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>
    /// フォトモード。時間を止めて、好きな場所・向き・ズームで、思い出の写真を撮る。
    /// 撮った写真は手札ではなく MemoryGallery に入る。戦っている間は使えない。
    /// </summary>
    public class FreePhotoMenu : GameMenu
    {
        const string FightingNote = "敵と戦っている間は、フォトモードを使えません";
        const string FullNote = "思い出がいっぱいです。ポーズメニューの「思い出」で、いらない写真を消すと撮れます";

        [Header("入力")]
        [Tooltip("InputSystem_Actions の UI/FreePhoto（開く・閉じる）")]
        [SerializeField] InputActionReference openAction;
        [Tooltip("InputSystem_Actions の FreePhoto/Shoot")]
        [SerializeField] InputActionReference shootAction;
        [Tooltip("InputSystem_Actions の FreePhoto/HideGuide（操作の案内を隠す）")]
        [SerializeField] InputActionReference hideGuideAction;

        [Header("撮る")]
        [SerializeField] FreePhotoCamera rig;
        [SerializeField] PhotoCamera photoCamera;
        [SerializeField] PhotoImageRecorder recorder;
        [SerializeField] MemoryGallery gallery;
        [SerializeField] SoundData shutterSound;
        [Tooltip("次に撮れるまでの時間（秒）")]
        [SerializeField, Min(0f)] float interval = 0.45f;

        [Header("表示")]
        [Tooltip("操作の案内のまとまり")]
        [SerializeField] CanvasGroup guide;
        [SerializeField] FreePhotoGuideItem[] guideItems = new FreePhotoGuideItem[0];
        [SerializeField] TMP_Text countLabel;
        [Tooltip("画面のまわりの枠。撮ったときに、少し縮む")]
        [SerializeField] RectTransform frame;
        [Tooltip("撮った写真を、少しの間出しておくところ")]
        [SerializeField] RawImage thumbnail;
        [SerializeField] CanvasGroup thumbnailGroup;
        [SerializeField, Min(0.1f)] float thumbnailTime = 1.6f;
        [SerializeField] TMP_Text noteLabel;
        [SerializeField, Min(0.1f)] float noteTime = 3f;

        [Header("使えないときの知らせ")]
        [SerializeField] RecordNoticeView notice;

        readonly List<Canvas> hiddenCanvases = new List<Canvas>();
        float nextShotTime;
        float noteEndTime;

        /// <summary>今、使えない理由。使えるなら null</summary>
        public string BlockedNote => EnemyBrain.AnyFighting ? FightingNote : null;

        protected override void OnEnable()
        {
            base.OnEnable();
            openAction.action.Enable();
        }

        protected override void OnDisable()
        {
            if (IsOpen) Restore();
            base.OnDisable();
        }

        void LateUpdate()
        {
            bool pressed = openAction.action.WasPressedThisFrame();
            if (!IsOpen)
            {
                if (pressed) TryOpen();
                return;
            }
            if (pressed || CancelPressed)
            {
                Restore();
                Close();
                return;
            }
            KeepPlayerStopped();
            rig.Tick(Time.unscaledDeltaTime);
            if (hideGuideAction.action.WasPressedThisFrame()) guide.alpha = guide.alpha > 0.5f ? 0f : 1f;
            if (shootAction.action.WasPressedThisFrame() && Time.unscaledTime >= nextShotTime) Shoot();
            noteLabel.alpha = Time.unscaledTime < noteEndTime ? 1f : 0f;
        }

        /// <summary>ほかのメニューを閉じたあとに開く（ポーズから）</summary>
        public void OpenAfterClose() => StartCoroutine(OpenNextFrame());

        IEnumerator OpenNextFrame()
        {
            yield return null;
            TryOpen();
        }

        void TryOpen()
        {
            if (!CanOpen) return;
            if (BlockedNote != null)
            {
                sounds.Play(UiSound.Error);
                notice.Show("フォトモード", BlockedNote);
                return;
            }
            Open();
            HideOtherScreens();
            // Open でカーソルが出るので、隠し直す。マウスでカメラを回す
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            rig.Begin();
            foreach (FreePhotoGuideItem item in guideItems) item.Refresh();
            guide.alpha = 1f;
            thumbnailGroup.alpha = 0f;
            noteEndTime = 0f;
            nextShotTime = Time.unscaledTime + interval;
            ShowCount();
        }

        void Restore()
        {
            rig.End();
            foreach (Canvas canvas in hiddenCanvases) if (canvas != null) canvas.enabled = true;
            hiddenCanvases.Clear();
            DOTween.Kill(this);
            thumbnail.texture = null;
        }

        /// <summary>敵の体力や案内など、ほかの画面の表示を全部隠す</summary>
        void HideOtherScreens()
        {
            Canvas own = GetComponentInParent<Canvas>(true).rootCanvas;
            foreach (Canvas canvas in FindObjectsByType<Canvas>(FindObjectsSortMode.None))
            {
                if (!canvas.enabled || !canvas.isRootCanvas || canvas == own || canvas.renderMode == RenderMode.WorldSpace) continue;
                canvas.enabled = false;
                hiddenCanvases.Add(canvas);
            }
        }

        void Shoot()
        {
            nextShotTime = Time.unscaledTime + interval;
            if (gallery.IsFull)
            {
                sounds.Play(UiSound.Error);
                noteLabel.text = FullNote;
                noteEndTime = Time.unscaledTime + noteTime;
                return;
            }
            PhotoPicture picture = new PhotoPicture(recorder.Record(photoCamera.ViewCamera));
            gallery.Add(picture);
            SoundPlayer.Play(shutterSound);
            ShowCount();
            ShowShot(picture);
        }

        void ShowCount() => countLabel.text = $"思い出　{gallery.Pictures.Count} / {gallery.Capacity}";

        /// <summary>撮れたことを、枠の動きと、すみの小さい写真で見せる。画面は光らせない</summary>
        void ShowShot(PhotoPicture picture)
        {
            DOTween.Kill(this, true);
            frame.DOScale(0.985f, 0.06f).SetLoops(2, LoopType.Yoyo).SetUpdate(true).SetTarget(this);
            PhotoPictureFitter.Show(thumbnail, picture.Image);
            // 絵はこのフレームを描き終わったときに入るので、少し待ってから出す
            DOTween.Sequence().SetUpdate(true).SetTarget(this)
                .AppendCallback(() => thumbnailGroup.alpha = 0f)
                .AppendInterval(0.06f)
                .Append(thumbnailGroup.DOFade(1f, 0.12f))
                .AppendInterval(thumbnailTime)
                .Append(thumbnailGroup.DOFade(0f, 0.4f));
        }
    }
}
