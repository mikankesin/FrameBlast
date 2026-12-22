using FrameBlast.Capturing;
using FrameBlast.Photography;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>
    /// 構えている間に出す、使い捨てカメラの表示。
    /// ・右下に、残りの数と持ち替えるボタンを出す
    /// ・持ち替えている間は、狙っている相手を捕まえられるかを上に出し、捕まえられるときはファインダーの枠の色を変える
    /// </summary>
    public class CaptureHudView : MonoBehaviour
    {
        [SerializeField] CaptureCamera captureCamera;

        [Header("ファインダーの枠")]
        [SerializeField] Image[] corners;
        [Tooltip("ふつうのカメラのとき")]
        [SerializeField] Color normalColor = new Color(1f, 1f, 1f, 0.85f);
        [Tooltip("使い捨てカメラで、まだ捕まえられないとき")]
        [SerializeField] Color waitingColor = new Color(0.62f, 0.72f, 0.9f, 0.9f);
        [Tooltip("今なら捕まえられるとき")]
        [SerializeField] Color readyColor = new Color(1f, 0.8f, 0.3f, 1f);

        [Header("使い捨てカメラ")]
        [SerializeField] ItemIconView icon;
        [SerializeField] TMP_Text keyLabel;
        [SerializeField] TMP_Text countLabel;
        [SerializeField] CanvasGroup itemGroup;
        [Tooltip("持ち替えている間だけ出す縁")]
        [SerializeField] GameObject activeOutline;
        [Tooltip("1 つも持っていないときの濃さ")]
        [SerializeField, Range(0f, 1f)] float emptyAlpha = 0.45f;

        [Header("説明")]
        [SerializeField] GameObject status;
        [SerializeField] TMP_Text statusLabel;
        [Tooltip("撮った結果を出しておく時間（秒）")]
        [SerializeField, Min(0f)] float resultTime = 1.6f;

        string result;
        float resultEndTime;

        void OnEnable()
        {
            result = null;
            icon.Show(captureCamera.Item);
            keyLabel.text = captureCamera.ButtonName;
            captureCamera.Captured += OnCaptured;
            captureCamera.Escaped += OnEscaped;
            captureCamera.Refused += OnRefused;
        }

        void OnDisable()
        {
            captureCamera.Captured -= OnCaptured;
            captureCamera.Escaped -= OnEscaped;
            captureCamera.Refused -= OnRefused;
        }

        void OnCaptured(Photo photo) => ShowResult($"{photo.Subject.DisplayName}を捕まえた！");
        void OnEscaped() => ShowResult("捕まえられなかった……");

        void OnRefused()
        {
            if (captureCamera.Count == 0) ShowResult("使い捨てカメラを持っていない");
        }

        void ShowResult(string text)
        {
            result = text;
            resultEndTime = Time.time + resultTime;
        }

        void LateUpdate()
        {
            bool active = captureCamera.IsActive;
            int count = captureCamera.Count;
            countLabel.text = count.ToString();
            itemGroup.alpha = count > 0 ? 1f : emptyAlpha;
            activeOutline.SetActive(active);

            Color color = !active ? normalColor : captureCamera.State == CaptureState.Ready ? readyColor : waitingColor;
            foreach (Image corner in corners) corner.color = color;

            bool showResult = result != null && Time.time < resultEndTime;
            status.SetActive(active || showResult);
            if (showResult) statusLabel.text = result;
            else if (active) statusLabel.text = Describe();
        }

        string Describe()
        {
            string target = captureCamera.TargetName;
            switch (captureCamera.State)
            {
                case CaptureState.Ready: return $"<color=#FFCC4D>{target}　今なら捕まえられる</color>";
                case CaptureState.TooHealthy: return $"{target}　体力を {captureCamera.Target.CaptureRatio * 100f:0}% 以下に減らそう";
                case CaptureState.CannotCapture: return $"{target}　捕まえられない";
                default: return "捕まえるモンスターを写そう";
            }
        }
    }
}
