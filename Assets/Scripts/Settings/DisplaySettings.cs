using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace FrameBlast.Settings
{
    /// <summary>画面の設定（画質・大きさ・フレームレート）を、Unity に反映する</summary>
    public static class DisplaySettings
    {
        const int MinHeight = 720;

        /// <summary>今の画面の大きさ</summary>
        static Vector2Int Native => new Vector2Int(Display.main.systemWidth, Display.main.systemHeight);

        /// <summary>
        /// 選べる解像度を、小さい順に返す。
        /// ウィンドウのときは、枠がはみ出さないように、画面より小さいものだけにする
        /// </summary>
        public static List<Vector2Int> Resolutions(bool fullscreen)
        {
            Vector2Int native = Native;
            List<Vector2Int> sizes = Screen.resolutions
                .Select(r => new Vector2Int(r.width, r.height))
                .Where(s => s.y >= MinHeight && (fullscreen ? s.x <= native.x && s.y <= native.y : s.x < native.x && s.y < native.y))
                .ToList();
            if (fullscreen || sizes.Count == 0) sizes.Add(native);
            return sizes.Distinct().OrderBy(s => s.x * s.y).ThenBy(s => s.x).ToList();
        }

        /// <summary>設定の解像度が、選べるもの（sizes）の何番目か。同じものがなければ、いちばん近いもの</summary>
        public static int IndexOf(SettingsData settings, List<Vector2Int> sizes)
        {
            Vector2Int wanted = settings.width > 0 ? new Vector2Int(settings.width, settings.height) : Native;
            int best = 0;
            for (int i = 1; i < sizes.Count; i++)
            {
                if ((sizes[i] - wanted).sqrMagnitude < (sizes[best] - wanted).sqrMagnitude) best = i;
            }
            return best;
        }

        public static void Apply(SettingsData settings)
        {
            ApplyQuality(Mathf.Clamp(settings.quality, 0, QualitySettings.names.Length - 1));
            // 画質を変えると垂直同期も変わるので、必ずあとで決める
            QualitySettings.vSyncCount = settings.frameRate == SettingsData.MatchDisplay ? 1 : 0;
            Application.targetFrameRate = settings.frameRate > 0 ? settings.frameRate : -1;

#if !UNITY_EDITOR
            List<Vector2Int> sizes = Resolutions(settings.fullscreen);
            Vector2Int size = sizes[IndexOf(settings, sizes)];
            FullScreenMode mode = settings.fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
            if (Screen.width != size.x || Screen.height != size.y || Screen.fullScreenMode != mode) Screen.SetResolution(size.x, size.y, mode);
#endif
        }

        static void ApplyQuality(int level)
        {
#if UNITY_EDITOR
            KeepProjectSettings(level);
#endif
            if (QualitySettings.GetQualityLevel() != level) QualitySettings.SetQualityLevel(level, true);
        }

#if UNITY_EDITOR
        static readonly Dictionary<int, int> projectVSync = new Dictionary<int, int>();
        static int projectLevel = -1;

        /// <summary>エディターでは、画質の変更がプロジェクトの設定に残ってしまう。再生を止めたときに元へ戻す</summary>
        static void KeepProjectSettings(int nextLevel)
        {
            if (projectLevel < 0)
            {
                projectLevel = QualitySettings.GetQualityLevel();
                Application.quitting += RestoreProjectSettings;
            }
            if (projectVSync.ContainsKey(nextLevel)) return;
            int before = QualitySettings.GetQualityLevel();
            QualitySettings.SetQualityLevel(nextLevel, false);
            projectVSync[nextLevel] = QualitySettings.vSyncCount;
            QualitySettings.SetQualityLevel(before, false);
        }

        static void RestoreProjectSettings()
        {
            Application.quitting -= RestoreProjectSettings;
            foreach (KeyValuePair<int, int> level in projectVSync)
            {
                QualitySettings.SetQualityLevel(level.Key, false);
                QualitySettings.vSyncCount = level.Value;
            }
            projectVSync.Clear();
            QualitySettings.SetQualityLevel(projectLevel, true);
            projectLevel = -1;
            Application.targetFrameRate = -1;
        }
#endif
    }
}
