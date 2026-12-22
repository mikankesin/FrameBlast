using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace FrameBlast.EditorTools
{
    /// <summary>
    /// 外部アセットの、圧縮されていない大きなテクスチャを圧縮する。
    /// 4096×4096 の圧縮なしは 1 枚で約 90 MB のビデオメモリを使い、足りなくなると画面がつっかえる。
    /// 取り込みが終わると ThirdPartyImporter から呼ばれる。大きさ（解像度）は変えない。
    /// </summary>
    public static class ThirdPartyTextureCompressor
    {
        const string ThirdPartyFolder = "Assets/ThirdParty";
        const int MinSize = 1024;

        [MenuItem("Assets/FrameBlast/外部アセットのテクスチャを圧縮する")]
        static void CompressNow()
        {
            int count = CompressAll();
            Debug.Log($"[ThirdParty] 圧縮されていないテクスチャを {count} 枚圧縮しました");
        }

        /// <summary>ThirdParty の中を調べて圧縮する。圧縮した枚数を返す</summary>
        public static int CompressAll()
        {
            if (!AssetDatabase.IsValidFolder(ThirdPartyFolder)) return 0;

            List<TextureImporter> targets = AssetDatabase.FindAssets("t:Texture2D", new[] { ThirdPartyFolder })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Distinct()
                .Select(path => AssetImporter.GetAtPath(path) as TextureImporter)
                .Where(NeedsCompression)
                .ToList();
            if (targets.Count == 0) return 0;

            // まとめて取り込み直す（1 枚ずつより速い）
            AssetDatabase.StartAssetEditing();
            try
            {
                foreach (TextureImporter importer in targets)
                {
                    importer.textureCompression = TextureImporterCompression.Compressed;
                    importer.SaveAndReimport();
                }
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
            }
            return targets.Count;
        }

        /// <summary>物の表面に貼る大きなテクスチャだけを対象にする（アイコンや画面の画像は、圧縮すると汚れが目立つ）</summary>
        static bool NeedsCompression(TextureImporter importer)
        {
            if (importer == null || importer.textureType != TextureImporterType.Default) return false;
            if (importer.textureCompression != TextureImporterCompression.Uncompressed) return false;
            importer.GetSourceTextureWidthAndHeight(out int width, out int height);
            return Mathf.Min(Mathf.Max(width, height), importer.maxTextureSize) >= MinSize;
        }
    }
}
