using System.Collections.Generic;
using System.IO;
using System.Linq;
using FrameBlast.Decorations;
using UnityEditor;
using UnityEngine;

namespace FrameBlast.EditorTools
{
    /// <summary>
    /// 写真のデコに使う画像を、フォルダーに入れるだけで使えるようにする。
    /// ・Assets/Art/Decorations/Stamps：スタンプ（背景の透けた PNG）
    /// ・Assets/Art/Decorations/Frames：写真に重ねるフレーム（真ん中の透けた PNG。横 3：縦 2）
    /// ・Assets/Art/Decorations/Patterns：自分で作るフレームの柄（白い所に柄の色が付く、くり返しの絵）
    /// ファイル名が id としてセーブに残るので、一度使った画像の名前は変えない。
    /// </summary>
    class DecoSetUpdater : AssetPostprocessor
    {
        const string Folder = "Assets/Art/Decorations";
        const string StampFolder = Folder + "/Stamps";
        const string FrameFolder = Folder + "/Frames";
        const string PatternFolder = Folder + "/Patterns";
        /// <summary>設定をそろえ終わった画像に付ける印</summary>
        const string SetUpMark = "FrameBlast.Decoration";

        static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
        {
            // OnPreprocessTexture は使わない（ほかの全部の画像まで、取り込み直しになることがあるため）
            foreach (string path in imported.Where(IsDecoration)) SetUp(path);
            if (imported.Concat(deleted).Concat(moved).Concat(movedFrom).Any(IsDecoration)) UpdateSets();
        }

        static bool IsDecoration(string path) => path.StartsWith(Folder + "/");

        /// <summary>初めて取り込んだ画像の設定をそろえる。あとから手で変えたら、そのままにする</summary>
        static void SetUp(string path)
        {
            if (!(AssetImporter.GetAtPath(path) is TextureImporter importer) || importer.userData == SetUpMark) return;
            bool isPattern = path.StartsWith(PatternFolder + "/");
            importer.userData = SetUpMark;
            importer.textureType = TextureImporterType.Default;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.alphaIsTransparency = !isPattern;
            importer.mipmapEnabled = true;
            importer.filterMode = FilterMode.Trilinear;
            importer.wrapMode = isPattern ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            importer.maxTextureSize = 1024;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.SaveAndReimport();
        }

        [MenuItem("FrameBlast/デコの画像をそろえる")]
        static void UpdateSets()
        {
            foreach (string guid in AssetDatabase.FindAssets($"t:{nameof(DecoSet)}"))
            {
                DecoSet set = AssetDatabase.LoadAssetAtPath<DecoSet>(AssetDatabase.GUIDToAssetPath(guid));
                SerializedObject target = new SerializedObject(set);
                Fill(target.FindProperty("stamps"), StampFolder);
                Fill(target.FindProperty("frames"), FrameFolder);
                Fill(target.FindProperty("patterns"), PatternFolder);
                if (target.ApplyModifiedPropertiesWithoutUndo()) AssetDatabase.SaveAssetIfDirty(set);
            }
        }

        /// <summary>今の並びは変えずに、消えた画像を除いて、新しい画像を最後に足す</summary>
        static void Fill(SerializedProperty list, string folder)
        {
            Dictionary<string, Texture2D> found = new Dictionary<string, Texture2D>();
            if (AssetDatabase.IsValidFolder(folder))
            {
                foreach (string path in AssetDatabase.FindAssets("t:Texture2D", new[] { folder }).Select(AssetDatabase.GUIDToAssetPath).OrderBy(p => p, System.StringComparer.Ordinal))
                    found[Path.GetFileNameWithoutExtension(path)] = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            }

            List<string> ids = new List<string>();
            for (int i = 0; i < list.arraySize; i++)
            {
                string id = list.GetArrayElementAtIndex(i).FindPropertyRelative("id").stringValue;
                if (found.ContainsKey(id) && !ids.Contains(id)) ids.Add(id);
            }
            ids.AddRange(found.Keys.Where(id => !ids.Contains(id)).ToList());

            if (list.arraySize != ids.Count) list.arraySize = ids.Count;
            for (int i = 0; i < ids.Count; i++)
            {
                SerializedProperty element = list.GetArrayElementAtIndex(i);
                SerializedProperty id = element.FindPropertyRelative("id"), texture = element.FindPropertyRelative("texture");
                if (id.stringValue != ids[i]) id.stringValue = ids[i];
                if (texture.objectReferenceValue != found[ids[i]]) texture.objectReferenceValue = found[ids[i]];
            }
        }
    }
}
