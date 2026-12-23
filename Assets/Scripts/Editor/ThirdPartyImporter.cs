using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace FrameBlast.EditorTools
{
    /// <summary>
    /// 購入・外部アセットを、自動で Assets/ThirdParty/ の中へ移す。
    /// ・.unitypackage（Asset Store の My Assets を含む）を取り込み終わったら、
    ///   Assets 直下に新しくできたフォルダやファイルを ThirdParty へ移す
    /// ・移動は AssetDatabase.MoveAsset で行うので GUID が変わらず、プレハブやシーンからの参照は切れない
    /// ・同じパッケージを入れ直したときは、Unity が GUID で ThirdParty の中のものを更新する
    /// ・スクリプト入りのパッケージは、取り込みの途中でスクリプトが読み込み直されて static の中身が消える。
    ///   そのため、取り込み中の記録は SessionState に残し、読み込み直しが終わってから移す
    /// ・このプロジェクトのフォルダ（Scripts や Settings など）の中身を上書きしたときは、コンソールに一覧を出す
    /// </summary>
    public class ThirdPartyImporter : AssetPostprocessor
    {
        const string ThirdPartyFolder = "Assets/ThirdParty";
        const string LogPrefix = "[ThirdParty] ";

        /// <summary>このプロジェクトのもの（自作・Git で管理するもの）。Assets 直下のこれらは移さない</summary>
        static readonly HashSet<string> ProjectEntries = new HashSet<string>
        {
            "Art", "Data", "Fonts", "Prefabs", "Scenes", "Scripts", "Settings", "ThirdParty", "TextMesh Pro",
            "InputSystem_Actions.inputactions",
        };

        /// <summary>Assets 直下でないと動かない、Unity の特別なフォルダ。移さずに警告だけ出す</summary>
        static readonly HashSet<string> SpecialFolders = new HashSet<string>
        {
            "Plugins", "Editor", "Editor Default Resources", "Gizmos", "Resources", "StreamingAssets", "Standard Assets",
        };

        /// <summary>取り込み中のパッケージの名前。取り込み中でなければ空</summary>
        const string PackageKey = "FrameBlast.ThirdPartyImporter.Package";
        /// <summary>取り込み中に入ってきたもののパスを、改行でつないだもの</summary>
        const string PathsKey = "FrameBlast.ThirdPartyImporter.Paths";

        [InitializeOnLoadMethod]
        static void Register()
        {
            AssetDatabase.importPackageStarted += OnImportStarted;
            AssetDatabase.importPackageCompleted += OnImportFinished;
            AssetDatabase.importPackageCancelled += OnImportCancelled;
            AssetDatabase.importPackageFailed += OnImportFailed;
            // 取り込みの途中で読み込み直されたときは、ここから続ける
            if (IsImporting) WaitAndOrganize();
        }

        static bool IsImporting => SessionState.GetString(PackageKey, "") != "";

        static void OnImportStarted(string packageName)
        {
            SessionState.SetString(PackageKey, string.IsNullOrEmpty(packageName) ? "?" : packageName);
            SessionState.EraseString(PathsKey);
        }

        static void OnImportCancelled(string packageName) => EndImport();

        static void OnImportFailed(string packageName, string error) => EndImport();

        static void OnImportFinished(string packageName) => WaitAndOrganize();

        static void EndImport()
        {
            SessionState.EraseString(PackageKey);
            SessionState.EraseString(PathsKey);
        }

        static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets, string[] movedAssets, string[] movedFromAssetPaths)
        {
            if (!IsImporting || importedAssets.Length == 0) return;
            string known = SessionState.GetString(PathsKey, "");
            SessionState.SetString(PathsKey, known + string.Join("\n", importedAssets) + "\n");
        }

        /// <summary>取り込み処理の途中で動かすと不安定なので、取り込みとコンパイルが落ち着いてから移す</summary>
        static void WaitAndOrganize()
        {
            EditorApplication.update -= OrganizeWhenReady;
            EditorApplication.update += OrganizeWhenReady;
        }

        static void OrganizeWhenReady()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating) return;
            EditorApplication.update -= OrganizeWhenReady;
            if (!IsImporting) return;

            string packageName = SessionState.GetString(PackageKey, "");
            List<string> imported = SessionState.GetString(PathsKey, "").Split('\n').Where(p => p != "").Distinct().ToList();
            EndImport();
            Organize(packageName, imported);
        }

        static void Organize(string packageName, List<string> imported)
        {
            HashSet<string> topEntries = new HashSet<string>();
            List<string> overwritten = new List<string>();
            foreach (string path in imported)
            {
                string top = GetTopEntry(path);
                if (top == null) continue;
                if (ProjectEntries.Contains(top))
                {
                    if (top != "ThirdParty" && !AssetDatabase.IsValidFolder(path)) overwritten.Add(path);
                    continue;
                }
                topEntries.Add(top);
            }

            List<string> moved = MoveToThirdParty(topEntries);
            if (moved.Count > 0)
                Debug.Log(LogPrefix + $"「{packageName}」を ThirdParty に移しました：{string.Join("、", moved)}");

            if (overwritten.Count > 0)
            {
                Debug.LogWarning(LogPrefix + $"「{packageName}」が、このプロジェクトのファイルを {overwritten.Count} 個上書きしました。" +
                    "意図しない変更なら、Git で元に戻してください（ProjectSettings も変わっていないか確かめてください）。\n" +
                    string.Join("\n", overwritten.Take(50)) + (overwritten.Count > 50 ? "\n…" : ""));
            }

            int compressed = ThirdPartyTextureCompressor.CompressAll();
            if (compressed > 0) Debug.Log(LogPrefix + $"圧縮されていないテクスチャを {compressed} 枚圧縮しました（ビデオメモリの節約）");
        }

        [MenuItem("Assets/FrameBlast/Assets 直下の外部アセットを ThirdParty にまとめる")]
        static void OrganizeNow()
        {
            List<string> candidates = AssetDatabase.GetSubFolders("Assets")
                .Concat(System.IO.Directory.GetFiles(Application.dataPath)
                    .Where(f => !f.EndsWith(".meta"))
                    .Select(f => "Assets/" + System.IO.Path.GetFileName(f)))
                .Select(GetTopEntry)
                .Where(name => name != null && !ProjectEntries.Contains(name))
                .Distinct()
                .ToList();

            if (candidates.Count == 0)
            {
                EditorUtility.DisplayDialog("ThirdParty にまとめる", "Assets 直下に、移すものはありません。", "OK");
                return;
            }

            string list = string.Join("\n", candidates.Select(c => "・" + c));
            if (!EditorUtility.DisplayDialog("ThirdParty にまとめる", $"次のものを Assets/ThirdParty に移します。\n\n{list}", "移す", "やめる")) return;

            List<string> moved = MoveToThirdParty(candidates);
            Debug.Log(LogPrefix + (moved.Count > 0 ? "ThirdParty に移しました：" + string.Join("、", moved) : "移したものはありません"));
        }

        /// <summary>Assets 直下のものを ThirdParty へ移す。移した名前の一覧を返す</summary>
        static List<string> MoveToThirdParty(IEnumerable<string> topEntries)
        {
            List<string> moved = new List<string>();
            if (!AssetDatabase.IsValidFolder(ThirdPartyFolder)) AssetDatabase.CreateFolder("Assets", "ThirdParty");

            foreach (string name in topEntries)
            {
                if (SpecialFolders.Contains(name))
                {
                    Debug.LogWarning(LogPrefix + $"Assets/{name} は Assets 直下でないと動かないので、移しませんでした。Git に入れるかどうかを確かめてください。");
                    continue;
                }
                string source = "Assets/" + name;
                if (AssetDatabase.LoadMainAssetAtPath(source) == null && !AssetDatabase.IsValidFolder(source)) continue;
                if (MoveOrMerge(source, ThirdPartyFolder + "/" + name)) moved.Add(name);
            }
            AssetDatabase.Refresh();
            return moved;
        }

        /// <summary>
        /// source を destination へ移す。移し先に同じ名前のフォルダがあれば、中身を 1 つずつ移して合わせる。
        /// 移し先に同じ名前のファイルがあるときは、上書きせずに残して警告する。
        /// </summary>
        static bool MoveOrMerge(string source, string destination)
        {
            bool sourceIsFolder = AssetDatabase.IsValidFolder(source);
            bool destinationExists = AssetDatabase.IsValidFolder(destination) || AssetDatabase.LoadMainAssetAtPath(destination) != null;

            if (!destinationExists)
            {
                string error = AssetDatabase.MoveAsset(source, destination);
                if (string.IsNullOrEmpty(error)) return true;
                Debug.LogError(LogPrefix + $"{source} を移せませんでした：{error}");
                return false;
            }

            if (!sourceIsFolder || !AssetDatabase.IsValidFolder(destination))
            {
                Debug.LogWarning(LogPrefix + $"{destination} がすでにあるので、{source} は移さずに残しました。");
                return false;
            }

            bool any = false;
            foreach (string child in GetChildren(source))
            {
                string childName = child.Substring(source.Length + 1);
                any |= MoveOrMerge(child, destination + "/" + childName);
            }
            if (GetChildren(source).Count == 0) AssetDatabase.DeleteAsset(source);
            return any;
        }

        static List<string> GetChildren(string folder)
        {
            string fullPath = System.IO.Path.Combine(Application.dataPath, folder.Substring("Assets/".Length));
            if (!System.IO.Directory.Exists(fullPath)) return new List<string>();
            return System.IO.Directory.GetFileSystemEntries(fullPath)
                .Where(p => !p.EndsWith(".meta"))
                .Select(p => folder + "/" + System.IO.Path.GetFileName(p))
                .ToList();
        }

        /// <summary>"Assets/Foo/Bar.png" → "Foo"。Assets の外なら null</summary>
        static string GetTopEntry(string path)
        {
            if (string.IsNullOrEmpty(path) || !path.StartsWith("Assets/")) return null;
            string rest = path.Substring("Assets/".Length);
            int slash = rest.IndexOf('/');
            return slash < 0 ? rest : rest.Substring(0, slash);
        }
    }
}
