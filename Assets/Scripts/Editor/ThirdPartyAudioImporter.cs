using System;
using UnityEditor;
using UnityEngine;

namespace FrameBlast.EditorTools
{
    /// <summary>
    /// ThirdParty に BGM を入れたとき、少しずつ読みながら流す設定（Streaming）にする。
    /// 初期設定のままだと、1 曲をまるごと展開して 30 MB 以上のメモリを使い、流し始めるときに画面が止まる。
    /// BGM は「BGM」という名前のフォルダに入れておく。はじめて取り込むときだけ変えるので、あとから手で変えてもよい。
    /// </summary>
    public class ThirdPartyAudioImporter : AssetPostprocessor
    {
        const string ThirdPartyFolder = "Assets/ThirdParty/";
        const string MusicFolder = "/BGM/";

        void OnPreprocessAudio()
        {
            if (!assetImporter.importSettingsMissing || !IsMusic(assetPath)) return;
            ApplyMusicSettings((AudioImporter)assetImporter);
        }

        public static bool IsMusic(string path)
        {
            return path.StartsWith(ThirdPartyFolder, StringComparison.Ordinal) && path.Contains(MusicFolder);
        }

        public static void ApplyMusicSettings(AudioImporter importer)
        {
            AudioImporterSampleSettings settings = importer.defaultSampleSettings;
            settings.loadType = AudioClipLoadType.Streaming;
            settings.compressionFormat = AudioCompressionFormat.Vorbis;
            settings.quality = 0.7f;
            importer.defaultSampleSettings = settings;
            importer.loadInBackground = true;
        }
    }
}
