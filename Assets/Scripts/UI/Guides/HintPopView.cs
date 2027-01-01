using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using FrameBlast.Guides;
using FrameBlast.Player;
using FrameBlast.Story;

namespace FrameBlast.UI
{
    /// <summary>
    /// 操作の案内を、枠を付けずに、人や物のそばへ小さく出す（場所は HintAnchor）。
    /// ポンと出て、やり終えると印が付き、上に消える。
    /// カメラが動き終わったあとに置くので、Cinemachine より後で動かす。
    /// </summary>
    [DefaultExecutionOrder(1100)]
    public class HintPopView : MonoBehaviour
    {
        [SerializeField] GuideRunner runner;
        [Tooltip("ボタンの名前を調べる操作の一覧（InputSystem_Actions）")]
        [SerializeField] InputActionAsset actions;
        [Header("表示")]
        [Tooltip("ワールドの場所に合わせて動かすもの")]
        [SerializeField] RectTransform pin;
        [Tooltip("出るとき・消えるときに、大きさと高さを変えるもの（pin の子）")]
        [SerializeField] RectTransform pop;
        [SerializeField] CanvasGroup group;
        [Tooltip("文とボタンを横に並べる場所")]
        [SerializeField] RectTransform content;
        [SerializeField] TMP_Text textPrefab;
        [SerializeField] GuideKeyView keyPrefab;
        [Tooltip("下の印。物を指すときだけ出す")]
        [SerializeField] Graphic pointer;
        [Tooltip("やり終えたら出す印")]
        [SerializeField] Graphic doneMark;
        [Header("置き方")]
        [Tooltip("プレイヤーの横に出すとき、体から右へどれだけ離すか（1920×1080 の画面で）")]
        [SerializeField] float playerOffset = 90f;
        [Tooltip("画面の端から空ける幅と高さ（1920×1080 の画面で）。長い文がはみ出さないようにする")]
        [SerializeField] Vector2 margin = new Vector2(300f, 130f);
        [Header("動き")]
        [SerializeField, Min(0.01f)] float popTime = 0.35f;
        [SerializeField, Min(0.01f)] float leaveTime = 0.25f;
        [Tooltip("消えるときに上がる高さ")]
        [SerializeField] float leaveRise = 26f;
        [SerializeField] UiSoundSet sounds;

        GuideTextBuilder text;
        Canvas canvas;
        GuideLine wanted;
        HintAnchor wantedAnchor;
        GuideLine shown;
        HintAnchor anchor;
        PlayerAim aim;
        bool isOpen;
        bool isDone;
        Tween motion;

        void Awake()
        {
            canvas = GetComponentInParent<Canvas>().rootCanvas;
            text = new GuideTextBuilder(actions, content, textPrefab, keyPrefab);
            group.alpha = 0f;
        }

        void OnEnable()
        {
            runner.LineChanged += OnLineChanged;
            runner.LineDone += OnLineDone;
        }

        void OnDisable()
        {
            runner.LineChanged -= OnLineChanged;
            runner.LineDone -= OnLineDone;
            motion?.Kill();
        }

        void OnLineChanged(GuideLine line)
        {
            wanted = line;
            wantedAnchor = runner.Zone != null ? runner.Zone.GetComponent<HintAnchor>() : null;
        }

        void OnLineDone()
        {
            if (!isOpen || shown != wanted) return;
            isDone = true;
            doneMark.gameObject.SetActive(true);
            doneMark.transform.SetAsLastSibling();
            sounds.Play(UiSound.Confirm);
        }

        void LateUpdate()
        {
            // 物語の場面の間は、プレイヤーが見つからなくなるので、先に消しておく
            if (Cutscene.InProgress)
            {
                if (isOpen) SetOpen(false);
                return;
            }
            PlayerHitReceiver player = PlayerHitReceiver.Current;
            Camera cam = Camera.main;
            if (player == null || cam == null) return;
            if (aim == null) aim = player.GetComponent<PlayerAim>();

            // 前のものが消えきってから、次のものに替える
            bool changing = shown != wanted;
            if (changing && !isOpen && group.alpha <= 0f) Prepare();

            Vector3 point = default;
            bool visible = shown != null && shown == wanted && anchor != null && Time.timeScale > 0f
                && !(anchor.FollowsPlayer && aim.IsAiming) && (isDone || (anchor.TryFind(player, out point) && IsInView(cam, point)));
            if (visible && !isDone) Place(cam, point);
            if (visible != isOpen) SetOpen(visible);
        }

        void Prepare()
        {
            shown = wanted;
            anchor = wantedAnchor;
            isDone = false;
            doneMark.gameObject.SetActive(false);
            if (shown == null || anchor == null) return;
            text.Build(shown.Text);
            pointer.enabled = !anchor.FollowsPlayer;
            pop.pivot = new Vector2(anchor.FollowsPlayer ? 0f : 0.5f, 0f);
            pop.anchoredPosition = Vector2.zero;
        }

        /// <summary>指すものが画面に映っているか。映っていないものの案内は出さない</summary>
        static bool IsInView(Camera cam, Vector3 point)
        {
            Vector3 view = cam.WorldToViewportPoint(point);
            return view.z > 0f && view.x > 0f && view.x < 1f && view.y > 0f && view.y < 1.1f;
        }

        void Place(Camera cam, Vector3 point)
        {
            ScreenPin.Place(cam, point, margin * canvas.scaleFactor, out Vector2 screen);
            if (anchor.FollowsPlayer) screen.x += playerOffset * canvas.scaleFactor;
            pin.position = screen;
        }

        void SetOpen(bool open)
        {
            isOpen = open;
            motion?.Kill();
            if (open)
            {
                pop.anchoredPosition = Vector2.zero;
                pop.localScale = Vector3.one * 0.4f;
                motion = DOTween.Sequence().SetLink(gameObject)
                    .Join(pop.DOScale(1f, popTime).SetEase(Ease.OutBack))
                    .Join(group.DOFade(1f, popTime * 0.5f));
                return;
            }
            // メニューを開いて時間が止まっている間も、消えるようにする
            motion = DOTween.Sequence().SetLink(gameObject).SetUpdate(true)
                .Join(pop.DOAnchorPosY(leaveRise, leaveTime).SetEase(Ease.OutCubic))
                .Join(group.DOFade(0f, leaveTime));
        }
    }
}
