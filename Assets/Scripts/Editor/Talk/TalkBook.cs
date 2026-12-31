using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FrameBlast.Quests;
using FrameBlast.Residents;
using UnityEditor;
using UnityEngine;

namespace FrameBlast.EditorTools
{
    /// <summary>
    /// 会話の表（Excel）と、ゲームのデータ（住人・クエスト・紙芝居）をやりとりする。
    /// 表のほうを元にする。間違いが 1 つでもあれば、データは何も変えない。
    /// </summary>
    static class TalkBook
    {
        const string DataFolder = "Assets/Data/Residents";

        /// <summary>表の中身を、データに入れる。入れられたら true</summary>
        public static bool Import(byte[] bytes)
        {
            List<ResidentData> residents = FindResidents();
            TalkBookContent content = new TalkBookContent(XlsxReader.Read(bytes), residents.Select(resident => resident.TalkName), FixedTextPages.CreateAll());
            content.Errors.AddRange(FindSameNames(residents));
            if (content.Errors.Count > 0)
            {
                Debug.LogError($"[会話] 表に間違いがあるので、取り込みませんでした（{content.Errors.Count} か所）\n{Join(content.Errors)}");
                return false;
            }

            List<string> changes = new List<string>();
            foreach (ResidentData resident in residents)
            {
                if (!content.Talks.ContainsKey(resident.TalkName)) content.Warnings.Add($"「{resident.TalkName}」が表にないので、前のままにしました");
                Apply(resident, content, changes);
            }
            foreach (IGrouping<UnityEngine.Object, KeyValuePair<FixedText, string>> group in content.Texts.GroupBy(text => text.Key.Target)) Apply(group.Key, group, changes);
            if (content.Warnings.Count > 0) Debug.LogWarning($"[会話] 確かめてほしいところ（{content.Warnings.Count} か所）\n{Join(content.Warnings)}");
            Debug.Log(changes.Count > 0 ? $"[会話] 表から取り込みました（{changes.Count} か所）\n{Join(changes)}" : "[会話] 表を読みました。変わったところはありません");
            return true;
        }

        /// <summary>今のゲームの会話から、表を作る。前の表があれば、メモは残す</summary>
        public static byte[] Export(byte[] oldBook)
        {
            List<ResidentData> residents = FindResidents();
            List<FixedTextPage> pages = FixedTextPages.CreateAll();
            List<string> same = FindSameNames(residents).ToList();
            if (same.Count > 0) throw new InvalidOperationException(Join(same));
            Dictionary<string, string> memos = oldBook == null
                ? new Dictionary<string, string>()
                : new TalkBookContent(XlsxReader.Read(oldBook), residents.Select(resident => resident.TalkName), pages).Memos;
            return XlsxWriter.Write(TalkBookPages.Create(residents, pages, memos));
        }

        static void Apply(ResidentData resident, TalkBookContent content, List<string> changes)
        {
            SerializedObject data = new SerializedObject(resident);
            string talk = resident.TalkName;
            if (content.Talks.TryGetValue(talk, out Dictionary<TalkScene, List<string>> scenes))
                foreach (TalkScene scene in TalkScene.All)
                {
                    List<string> lines = scenes.TryGetValue(scene, out List<string> found) ? found : new List<string>();
                    SerializedProperty property = data.FindProperty(scene.Property);
                    if (scene.IsSingle ? SetText(property, lines.FirstOrDefault() ?? "") : SetLines(property, lines)) changes.Add($"{talk}・{scene.Label}");
                }
            if (content.Names.TryGetValue(talk, out string name) && SetText(data.FindProperty("displayName"), name)) changes.Add($"{talk}・名前");
            if (content.Wishes.TryGetValue(talk, out string wish) && SetText(data.FindProperty("wish.label"), wish)) changes.Add($"{talk}・頼みごと");
            if (data.ApplyModifiedPropertiesWithoutUndo()) AssetDatabase.SaveAssetIfDirty(resident);
        }

        static void Apply(UnityEngine.Object target, IEnumerable<KeyValuePair<FixedText, string>> texts, List<string> changes)
        {
            SerializedObject data = new SerializedObject(target);
            int count = texts.Count(text => SetText(data.FindProperty(text.Key.Path), text.Value));
            if (count == 0) return;
            changes.Add($"{(target is QuestData quest ? $"クエスト「{quest.Title}」" : "紙芝居")}（{count} か所）");
            data.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssetIfDirty(target);
        }

        static bool SetText(SerializedProperty property, string text)
        {
            if (property.stringValue == text) return false;
            property.stringValue = text;
            return true;
        }

        static bool SetLines(SerializedProperty property, List<string> lines)
        {
            bool isChanged = property.arraySize != lines.Count;
            property.arraySize = lines.Count;
            for (int i = 0; i < lines.Count; i++) isChanged |= SetText(property.GetArrayElementAtIndex(i), lines[i]);
            return isChanged;
        }

        static IEnumerable<string> FindSameNames(IEnumerable<ResidentData> residents)
        {
            return residents.GroupBy(resident => resident.TalkName).Where(group => group.Count() > 1)
                .Select(group => $"話の名前「{group.Key}」が、{string.Join("と", group.Select(resident => resident.name))} で重なっています");
        }

        /// <summary>村・町・遺跡番の順。同じシートの中は、ファイルの名前の順</summary>
        static List<ResidentData> FindResidents()
        {
            string[] sheets = { "村", "町", "遺跡番" };
            return AssetDatabase.FindAssets($"t:{nameof(ResidentData)}", new[] { DataFolder })
                .Select(AssetDatabase.GUIDToAssetPath)
                .OrderBy(path => Path.GetFileName(path), StringComparer.Ordinal)
                .Select(AssetDatabase.LoadAssetAtPath<ResidentData>)
                .OrderBy(resident => Array.IndexOf(sheets, resident.TalkSheet) is int order && order >= 0 ? order : sheets.Length)
                .ToList();
        }

        static string Join(IEnumerable<string> lines) => string.Join("\n", lines.Select(line => "・" + line));
    }
}
