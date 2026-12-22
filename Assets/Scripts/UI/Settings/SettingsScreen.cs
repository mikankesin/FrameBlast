using System;
using System.Collections.Generic;
using System.Linq;
using FrameBlast.Settings;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>
    /// 設定画面。タイトルとポーズメニューの両方から開く。
    /// 見回しの速さなどはすぐに、画面が一瞬止まるもの（画質・解像度）は選び終わったころに反映する。
    /// </summary>
    public class SettingsScreen : MonoBehaviour
    {
        const float MinLookSpeed = 0.2f;
        const float LookSpeedStep = 0.1f;
        const int LookSpeedCount = 29;

        static readonly string[] speedNames = Enumerable.Range(0, LookSpeedCount).Select(i => SpeedAt(i).ToString("0.0")).ToArray();
        static readonly string[] onOff = { "オフ", "オン" };
        static readonly string[] qualityNames = { "高い", "ふつう", "軽い" };
        static readonly string[] windowNames = { "フルスクリーン", "ウィンドウ" };
        static readonly int[] frameRates = { SettingsData.MatchDisplay, 30, 60, 120, SettingsData.Unlimited };

        [Header("操作")]
        [SerializeField] SettingRowView lookSpeedRow;
        [SerializeField] SettingRowView aimLookSpeedRow;
        [SerializeField] SettingRowView invertRow;

        [Header("画面")]
        [SerializeField] SettingRowView qualityRow;
        [SerializeField] SettingRowView windowRow;
        [SerializeField] SettingRowView resolutionRow;
        [SerializeField] SettingRowView frameRateRow;
        [Tooltip("画面の設定を選んでから、反映するまでの時間（秒）。その間の変更は 1 回にまとめる")]
        [SerializeField, Min(0f)] float displayDelay = 0.5f;

        [Header("共通")]
        [SerializeField] TMP_Text descriptionLabel;
        [SerializeField] Button resetButton;
        [SerializeField] Button closeButton;
        [Tooltip("開いている間、隠しておくもの（後ろのメニューなど）")]
        [SerializeField] GameObject[] hideWhileOpen;

        List<Vector2Int> sizes;
        float applyTime = float.PositiveInfinity;

        public bool IsOpen => gameObject.activeSelf;

        /// <summary>閉じたとき。開いた側は、元のボタンを選び直す</summary>
        public event Action Closed;

        void Awake()
        {
            lookSpeedRow.Changed += i => Change(s => s.lookSpeed = SpeedAt(i));
            aimLookSpeedRow.Changed += i => Change(s => s.aimLookSpeed = SpeedAt(i));
            invertRow.Changed += i => Change(s => s.invertY = i == 1);
            qualityRow.Changed += i => ChangeDisplay(s => s.quality = i);
            windowRow.Changed += i => ChangeDisplay(s => s.fullscreen = i == 0);
            resolutionRow.Changed += i => ChangeDisplay(s => { s.width = sizes[i].x; s.height = sizes[i].y; });
            frameRateRow.Changed += i => ChangeDisplay(s => s.frameRate = frameRates[i]);

            foreach (SettingRowView row in GetComponentsInChildren<SettingRowView>(true)) row.Focused += r => descriptionLabel.text = r.Description;
            resetButton.onClick.AddListener(ResetAll);
            closeButton.onClick.AddListener(Close);
        }

        static float SpeedAt(int index) => MinLookSpeed + LookSpeedStep * index;
        static int SpeedIndex(float speed) => Mathf.RoundToInt((speed - MinLookSpeed) / LookSpeedStep);

        public void Open()
        {
            foreach (GameObject hidden in hideWhileOpen) hidden.SetActive(false);
            gameObject.SetActive(true);
#if !UNITY_EDITOR
            // Alt＋Enter で切り替えられていることがある
            GameSettings.Current.fullscreen = Screen.fullScreen;
#endif
            ShowAll();
        }

        public void Close()
        {
            ApplyDisplay();
            GameSettings.Save();
            gameObject.SetActive(false);
            foreach (GameObject hidden in hideWhileOpen) hidden.SetActive(true);
            Closed?.Invoke();
        }

        void ShowAll()
        {
            SettingsData settings = GameSettings.Current;
            lookSpeedRow.Show(speedNames, SpeedIndex(settings.lookSpeed));
            aimLookSpeedRow.Show(speedNames, SpeedIndex(settings.aimLookSpeed));
            invertRow.Show(onOff, settings.invertY ? 1 : 0);
            qualityRow.Show(qualityNames, settings.quality);
            windowRow.Show(windowNames, settings.fullscreen ? 0 : 1);
            frameRateRow.Show(frameRates.Select(FrameRateName).ToArray(), Array.IndexOf(frameRates, settings.frameRate));
            ShowResolutions();
        }

        /// <summary>選べる解像度は、フルスクリーンかウィンドウかで変わる</summary>
        void ShowResolutions()
        {
            sizes = DisplaySettings.Resolutions(GameSettings.Current.fullscreen);
            resolutionRow.Show(sizes.Select(s => $"{s.x} × {s.y}").ToArray(), DisplaySettings.IndexOf(GameSettings.Current, sizes));
        }

        static string FrameRateName(int rate)
        {
            switch (rate)
            {
                case SettingsData.MatchDisplay: return "画面に合わせる";
                case SettingsData.Unlimited: return "上限なし";
                default: return rate.ToString();
            }
        }

        void Change(Action<SettingsData> change)
        {
            change(GameSettings.Current);
            GameSettings.NotifyChanged();
        }

        void ChangeDisplay(Action<SettingsData> change)
        {
            bool wasFullscreen = GameSettings.Current.fullscreen;
            Change(change);
            if (GameSettings.Current.fullscreen != wasFullscreen) ShowResolutions();
            applyTime = Time.unscaledTime + displayDelay;
        }

        void Update()
        {
            if (Time.unscaledTime >= applyTime) ApplyDisplay();
        }

        void ApplyDisplay()
        {
            if (float.IsPositiveInfinity(applyTime)) return;
            applyTime = float.PositiveInfinity;
            DisplaySettings.Apply(GameSettings.Current);
        }

        void ResetAll()
        {
            GameSettings.ResetToDefault();
            ShowAll();
            applyTime = Time.unscaledTime;
        }
    }
}
