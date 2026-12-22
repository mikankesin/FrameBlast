using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace FrameBlast.Settings
{
    /// <summary>
    /// 設定。ゲームが始まるときに読んで反映する。
    /// セーブとは別のファイルなので、「はじめから」を選んでも残る。
    /// </summary>
    public static class GameSettings
    {
        static string FilePath => Path.Combine(Application.persistentDataPath, "settings.json");

        public static SettingsData Current { get; private set; } = new SettingsData();

        /// <summary>設定が変わったとき。すぐ反映するもの（見回しの速さなど）が使う</summary>
        public static event Action Changed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Initialize()
        {
            Changed = null;
            Current = Read();
            DisplaySettings.Apply(Current);
        }

        static SettingsData Read()
        {
            try
            {
                if (File.Exists(FilePath)) return JsonUtility.FromJson<SettingsData>(File.ReadAllText(FilePath, Encoding.UTF8)) ?? new SettingsData();
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"[Settings] 設定を読めなかったので、初期設定で始めます。{exception.Message}");
            }
            return new SettingsData();
        }

        /// <summary>Current を書き換えたあとに呼ぶ</summary>
        public static void NotifyChanged() => Changed?.Invoke();

        /// <summary>すべて初期設定に戻す</summary>
        public static void ResetToDefault()
        {
            Current = new SettingsData();
            NotifyChanged();
        }

        /// <summary>ファイルに残す。書けなくても、今回のゲームの間は反映されたまま</summary>
        public static void Save()
        {
            try
            {
                File.WriteAllText(FilePath, JsonUtility.ToJson(Current, true), Encoding.UTF8);
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"[Settings] 設定を残せませんでした。{exception.Message}");
            }
        }
    }
}
