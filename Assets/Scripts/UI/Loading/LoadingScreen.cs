using System.Collections;
using FrameBlast.Saving;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>
    /// シーンを切り替える間に出すロード画面。
    /// ヒントと一緒に写真を 1 枚出し、読み込みが進むほど、現像されるようにはっきり見えてくる。
    /// 読み込みのあと、画面の動きが落ち着いてから消える。
    /// </summary>
    public class LoadingScreen : MonoBehaviour
    {
        /// <summary>1 フレームで進める時間の上限（秒）。読み込みで止まったとき、表示が飛ばないようにする</summary>
        const float MaxStep = 0.05f;
        /// <summary>シーンを読み終わったところの進み具合。残りは、画面が落ち着くのを待つ分</summary>
        const float LoadedProgress = 0.9f;

        [SerializeField] CanvasGroup group;
        [SerializeField] LoadingTips tips;
        [SerializeField] MonochromePhotos photos;

        [Header("表示")]
        [SerializeField] TMP_Text titleLabel;
        [SerializeField] TMP_Text textLabel;
        [SerializeField] TMP_Text percentLabel;
        [SerializeField] Image photo;
        [Tooltip("進み具合のバー（Image Type を Filled にする）")]
        [SerializeField] Image bar;
        [Tooltip("現像する前の写真の色")]
        [SerializeField] Color undeveloped = new Color(0.12f, 0.1f, 0.08f);

        [Header("時間（秒）")]
        [SerializeField, Min(0.01f)] float fadeTime = 0.35f;
        [Tooltip("読み込みが速くても、これだけは出しておく。一瞬だけ出て、ちらつくのを防ぐ")]
        [SerializeField, Min(0f)] float minShowTime = 1.5f;
        [Tooltip("次のヒントに替わるまでの時間")]
        [SerializeField, Min(1f)] float tipInterval = 7f;

        [Header("落ち着いたとみなす条件")]
        [Tooltip("1 フレームがこの時間より短ければ、落ち着いている（秒）")]
        [SerializeField, Min(0.001f)] float calmFrameTime = 0.05f;
        [Tooltip("続けて落ち着いていてほしいフレーム数")]
        [SerializeField, Min(1)] int calmFrames = 8;
        [Tooltip("落ち着かなくても、これだけ待ったら消す（秒）")]
        [SerializeField, Min(0f)] float maxSettleTime = 3f;

        float targetProgress;
        float progress;
        float tipTimeLeft;
        int tipIndex;

        public bool IsLoading { get; private set; }

        static float Step => Mathf.Min(Time.unscaledDeltaTime, MaxStep);

        void Awake()
        {
            group.alpha = 0f;
            group.blocksRaycasts = false;
        }

        /// <summary>ロード画面を出して、sceneName に切り替える。写真の色は、今の世界に合わせる</summary>
        public void Load(string sceneName) => Load(sceneName, GameSaver.Current != null && GameSaver.Current.IsColorless);

        /// <summary>ロード画面を出して、sceneName に切り替える。colorless なら、写真を白黒で出す</summary>
        public void Load(string sceneName, bool colorless)
        {
            if (IsLoading) return;
            if (!Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogError($"[Loading] シーン「{sceneName}」が Build Profiles の Scene List にありません", this);
                return;
            }
            IsLoading = true;
            photos.Show(colorless);
            // シーンが替わっても残るようにする。終わったら自分で消える
            transform.SetParent(null);
            DontDestroyOnLoad(gameObject);
            StartCoroutine(Run(sceneName));
        }

        IEnumerator Run(string sceneName)
        {
            tipIndex = Random.Range(0, tips.Count);
            ShowTip();
            Apply();
            group.blocksRaycasts = true;
            yield return Fade(1f);

            AsyncOperation loading = SceneManager.LoadSceneAsync(sceneName);
            loading.allowSceneActivation = false;
            // allowSceneActivation が false の間、progress は 0.9 で止まる
            for (float shown = 0f; loading.progress < 0.9f || shown < minShowTime || progress < targetProgress; shown += Step)
            {
                targetProgress = Mathf.Clamp01(loading.progress / 0.9f) * LoadedProgress;
                yield return null;
            }
            loading.allowSceneActivation = true;
            while (!loading.isDone) yield return null;

            yield return WaitUntilCalm();
            targetProgress = 1f;
            while (progress < 1f) yield return null;
            yield return Fade(0f);
            Destroy(gameObject);
        }

        /// <summary>シーンが始まった直後は、描く準備でつっかえる。それが終わるまで待つ</summary>
        IEnumerator WaitUntilCalm()
        {
            int calm = 0;
            float limit = Time.realtimeSinceStartup + maxSettleTime;
            while (calm < calmFrames && Time.realtimeSinceStartup < limit)
            {
                yield return null;
                calm = Time.unscaledDeltaTime < calmFrameTime ? calm + 1 : 0;
            }
        }

        IEnumerator Fade(float target)
        {
            while (!Mathf.Approximately(group.alpha, target))
            {
                group.alpha = Mathf.MoveTowards(group.alpha, target, Step / fadeTime);
                yield return null;
            }
        }

        void Update()
        {
            if (!IsLoading) return;
            progress = Mathf.MoveTowards(progress, targetProgress, Step * 1.5f);
            Apply();

            tipTimeLeft -= Step;
            if (tipTimeLeft > 0f) return;
            tipIndex = (tipIndex + 1) % tips.Count;
            ShowTip();
        }

        void ShowTip()
        {
            LoadingTip tip = tips[tipIndex];
            titleLabel.text = tip.Title;
            textLabel.text = tip.Text;
            photo.sprite = tip.Photo;
            tipTimeLeft = tipInterval;
        }

        void Apply()
        {
            bar.fillAmount = progress;
            percentLabel.text = $"{Mathf.FloorToInt(progress * 100f)}%";
            photo.color = Color.Lerp(undeveloped, Color.white, progress);
        }
    }
}
