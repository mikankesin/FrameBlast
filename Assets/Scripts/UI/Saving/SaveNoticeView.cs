using FrameBlast.Saving;
using TMPro;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>
    /// セーブのお知らせ。続きから始まったとき・メニューを閉じてセーブしたとき・失敗したときに出す。
    /// 戦っている間などの自動セーブは、じゃまになるので知らせない。
    /// </summary>
    public class SaveNoticeView : MonoBehaviour
    {
        [SerializeField] CanvasGroup group;
        [SerializeField] TMP_Text label;
        [SerializeField] Color normalColor = Color.white;
        [SerializeField] Color errorColor = new Color(1f, 0.45f, 0.35f);
        [Tooltip("出しておく時間（秒）")]
        [SerializeField, Min(0f)] float showTime = 2f;
        [Tooltip("失敗を知らせる時間（秒）")]
        [SerializeField, Min(0f)] float errorShowTime = 6f;
        [Tooltip("出る・消えるのにかかる時間（秒）")]
        [SerializeField, Min(0.01f)] float fadeTime = 0.25f;

        /// <summary>1 フレームで進める時間の上限（秒）。始まりの読み込みで止まっている間に、消えてしまわないようにする</summary>
        const float MaxStep = 0.1f;

        GameSaver saver;
        float timeLeft;

        void Start()
        {
            group.alpha = 0f;
            saver = GameSaver.Current;
            if (saver == null) return;
            saver.Saved += OnSaved;
            saver.Failed += OnFailed;
            if (saver.IsBlocked) Show("前のセーブを開けませんでした。今回の分は残りません", errorColor, errorShowTime);
            else if (saver.Continued) Show("前回の続きから始めます", normalColor, showTime);
        }

        void OnDestroy()
        {
            if (saver == null) return;
            saver.Saved -= OnSaved;
            saver.Failed -= OnFailed;
        }

        void OnSaved(bool show)
        {
            if (show) Show("セーブしました", normalColor, showTime);
        }

        void OnFailed() => Show("セーブできませんでした。少したってから、もう一度試します", errorColor, errorShowTime);

        void Show(string text, Color color, float time)
        {
            label.text = text;
            label.color = color;
            timeLeft = time;
        }

        void Update()
        {
            float step = Mathf.Min(Time.unscaledDeltaTime, MaxStep);
            timeLeft -= step;
            group.alpha = Mathf.MoveTowards(group.alpha, timeLeft > 0f ? 1f : 0f, step / fadeTime);
        }
    }
}
