using System.Collections.Generic;
using System.Linq;
using FrameBlast.Abilities;
using FrameBlast.Items;
using FrameBlast.Photography;
using FrameBlast.Saving;
using FrameBlast.Skills;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace FrameBlast.EditorTools
{
    /// <summary>
    /// セーブ用のデータの一覧（GameDataCatalog）を、Assets/Data の中身に自動でそろえる。
    /// 一覧に入れ忘れると、そのアイテムがセーブから消えてしまうため、再生とビルドの前にも確かめる。
    /// id の付け忘れや重なりも知らせる。
    /// </summary>
    class GameDataCatalogUpdater : AssetPostprocessor, IPreprocessBuildWithReport
    {
        const string DataFolder = "Assets/Data";

        static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
        {
            if (imported.Concat(deleted).Concat(moved).Concat(movedFrom).Any(IsData)) UpdateCatalogs();
        }

        [InitializeOnLoadMethod]
        static void WatchPlayMode()
        {
            EditorApplication.playModeStateChanged += state =>
            {
                if (state == PlayModeStateChange.ExitingEditMode) UpdateCatalogs();
            };
        }

        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report) => UpdateCatalogs();

        static bool IsData(string path) => path.StartsWith(DataFolder + "/") && path.EndsWith(".asset");

        static void UpdateCatalogs()
        {
            foreach (GameDataCatalog catalog in FindAll<GameDataCatalog>()) UpdateCatalog(catalog);
        }

        static void UpdateCatalog(GameDataCatalog catalog)
        {
            SerializedObject target = new SerializedObject(catalog);
            Fill(target.FindProperty("items"), FindAll<ItemData>(), i => i.Id);
            Fill(target.FindProperty("subjects"), FindAll<SubjectData>(), s => s.Id);
            Fill(target.FindProperty("skills"), FindAll<SkillData>(), s => s.Id);
            Fill(target.FindProperty("abilities"), FindAll<CameraAbilityData>(), a => a.Id);
            if (target.ApplyModifiedPropertiesWithoutUndo()) AssetDatabase.SaveAssetIfDirty(catalog);
        }

        static void Fill<T>(SerializedProperty list, List<T> assets, System.Func<T, string> idOf) where T : ScriptableObject
        {
            foreach (T asset in assets.Where(a => string.IsNullOrEmpty(idOf(a))))
                Debug.LogError($"[Save] {asset.name} に id がありません。このままではセーブに残りません", asset);
            foreach (IGrouping<string, T> same in assets.Where(a => !string.IsNullOrEmpty(idOf(a))).GroupBy(idOf).Where(g => g.Count() > 1))
                Debug.LogError($"[Save] id「{same.Key}」が重なっています：{string.Join("、", same.Select(a => a.name))}", same.First());

            if (list.arraySize != assets.Count) list.arraySize = assets.Count;
            for (int i = 0; i < assets.Count; i++)
            {
                SerializedProperty element = list.GetArrayElementAtIndex(i);
                if (element.objectReferenceValue != assets[i]) element.objectReferenceValue = assets[i];
            }
        }

        static List<T> FindAll<T>() where T : ScriptableObject
        {
            return AssetDatabase.FindAssets($"t:{typeof(T).Name}", new[] { DataFolder })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Distinct()
                .OrderBy(path => path, System.StringComparer.Ordinal)
                .Select(AssetDatabase.LoadAssetAtPath<T>)
                .Where(asset => asset != null)
                .ToList();
        }
    }
}
