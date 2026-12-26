using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace FrameBlast.EditorTools
{
    /// <summary>
    /// どの数字を、保存したときの値からどう変えたかを覚えておく。
    /// インスペクターでの変更や、元に戻す（Ctrl+Z）にも気づく。再生を始めたり止めたりしても忘れない。
    /// </summary>
    sealed class BalanceTracker : IDisposable
    {
        const string SessionKey = "FrameBlast.Balance.Changes";

        /// <summary>見張っているもの 1 つ</summary>
        sealed class Tracked
        {
            public string Id;
            public int DirtyCount;
            public readonly Dictionary<string, string> Values = new Dictionary<string, string>();
        }

        /// <summary>まだ保存していない変更 1 つ</summary>
        [Serializable]
        sealed class Change
        {
            public string id;
            public string path;
            public string saved;
        }

        [Serializable]
        sealed class ChangeList
        {
            public List<Change> items = new List<Change>();
        }

        readonly Dictionary<Object, Tracked> tracked = new Dictionary<Object, Tracked>();
        readonly Dictionary<string, Object> byId = new Dictionary<string, Object>();
        /// <summary>保存したときの値に戻った項目がある、データやプレハブの場所</summary>
        readonly HashSet<string> settled = new HashSet<string>();
        ChangeList changes = new ChangeList();

        /// <summary>数字が変わったとき（変わったもの、変わった項目）</summary>
        public event Action<Object, IReadOnlyList<string>> ValuesChanged;
        /// <summary>変えた印を付け直すとき（変えた・保存した・戻した）</summary>
        public event Action MarksChanged;

        /// <summary>まだ保存していない変更の数</summary>
        public int ChangeCount => changes.items.Count;

        public BalanceTracker()
        {
            string json = SessionState.GetString(SessionKey, "");
            if (json.Length > 0) changes = JsonUtility.FromJson<ChangeList>(json);
            Undo.undoRedoPerformed += OnUndoRedo;
        }

        public void Dispose() => Undo.undoRedoPerformed -= OnUndoRedo;

        public void Track(Object target)
        {
            if (target == null || tracked.ContainsKey(target)) return;
            Tracked entry = new Tracked { Id = GlobalObjectId.GetGlobalObjectIdSlow(target).ToString() };
            tracked.Add(target, entry);
            byId[entry.Id] = target;
            Read(target, entry, null);
        }

        /// <summary>変わったものがないか調べる。軽いので、こまめに呼んでよい</summary>
        public void Poll()
        {
            bool marks = false;
            foreach (KeyValuePair<Object, Tracked> pair in tracked)
            {
                if (pair.Key != null && EditorUtility.GetDirtyCount(pair.Key) != pair.Value.DirtyCount) marks |= Reread(pair.Key, pair.Value);
            }
            // Ctrl+S など、このウィンドウの外で保存されたものは、変更から外す
            marks |= changes.items.RemoveAll(change => byId.TryGetValue(change.id, out Object target) && (target == null || !EditorUtility.IsDirty(target))) > 0;
            Settle();
            if (marks) Remember();
        }

        /// <summary>
        /// 取り消しとやり直しでは、数字が変わっても「変更あり」にならず、そのままでは保存されないことがある。
        /// 全部読み直して、変わっていたものに付け直す。
        /// </summary>
        void OnUndoRedo()
        {
            bool marks = false;
            foreach (KeyValuePair<Object, Tracked> pair in tracked)
            {
                if (pair.Key == null || !Reread(pair.Key, pair.Value)) continue;
                marks = true;
                EditorUtility.SetDirty(pair.Key);
                pair.Value.DirtyCount = EditorUtility.GetDirtyCount(pair.Key);
            }
            if (marks) Remember();
        }

        /// <summary>読み直して、変わった項目があれば知らせる</summary>
        bool Reread(Object target, Tracked entry)
        {
            List<string> changed = new List<string>();
            Read(target, entry, changed);
            if (changed.Count > 0) ValuesChanged?.Invoke(target, changed);
            return changed.Count > 0;
        }

        /// <summary>今の値を読む。changed を渡すと、前に読んだときから変わった項目を入れて、変更として覚える</summary>
        void Read(Object target, Tracked entry, List<string> changed)
        {
            entry.DirtyCount = EditorUtility.GetDirtyCount(target);
            using SerializedObject serialized = new SerializedObject(target);
            foreach (SerializedProperty property in BalanceValue.All(serialized))
            {
                string path = property.propertyPath;
                string now = BalanceValue.Read(property);
                bool known = entry.Values.TryGetValue(path, out string before);
                entry.Values[path] = now;
                if (changed == null || !known || before == now) continue;
                changed.Add(path);
                Record(target, entry.Id, path, before, now);
            }
        }

        void Record(Object target, string id, string path, string before, string now)
        {
            Change change = Find(id, path);
            if (change == null) changes.items.Add(new Change { id = id, path = path, saved = before });
            else if (change.saved == now)
            {
                changes.items.Remove(change);
                settled.Add(AssetDatabase.GetAssetPath(target));
            }
        }

        /// <summary>
        /// Unity は、プレハブの取り消しとやり直しを、その場でファイルに書き込む。
        /// 全部の数字が保存したときの値に戻ったものは、ファイルの中身もそろえる。
        /// </summary>
        void Settle()
        {
            if (settled.Count == 0) return;
            settled.ExceptWith(ChangedPaths());
            WriteFiles(settled);
            settled.Clear();
        }

        Change Find(string id, string path) => changes.items.Find(change => change.path == path && change.id == id);

        /// <summary>保存したときの値。変えていなければ null</summary>
        public string SavedValue(SerializedProperty property)
        {
            return tracked.TryGetValue(property.serializedObject.targetObject, out Tracked entry) ? Find(entry.Id, property.propertyPath)?.saved : null;
        }

        /// <summary>変えたものだけをファイルに保存する</summary>
        public void Save()
        {
            Poll();
            WriteFiles(ChangedPaths());
            changes.items.Clear();
            Remember();
        }

        /// <summary>変えた数字がある、データやプレハブの場所</summary>
        HashSet<string> ChangedPaths()
        {
            HashSet<string> paths = new HashSet<string>();
            foreach (Change change in changes.items)
            {
                Object target = Resolve(change);
                if (target != null) paths.Add(AssetDatabase.GetAssetPath(target));
            }
            return paths;
        }

        void WriteFiles(IEnumerable<string> paths)
        {
            foreach (string path in paths) AssetDatabase.SaveAssetIfDirty(AssetDatabase.GUIDFromAssetPath(path));
            foreach (KeyValuePair<Object, Tracked> pair in tracked)
            {
                if (pair.Key != null) pair.Value.DirtyCount = EditorUtility.GetDirtyCount(pair.Key);
            }
        }

        /// <summary>変えた数字を、全部、保存したときの値に戻す（Ctrl+Z で取り消せる）</summary>
        public void Revert()
        {
            Poll();
            foreach (Change change in changes.items.ToArray())
            {
                Object target = Resolve(change);
                if (target == null) continue;
                using SerializedObject serialized = new SerializedObject(target);
                SerializedProperty property = serialized.FindProperty(change.path);
                if (property == null) continue;
                BalanceValue.Write(property, change.saved);
                serialized.ApplyModifiedProperties();
            }
            Poll();
        }

        Object Resolve(Change change)
        {
            if (byId.TryGetValue(change.id, out Object target)) return target;
            return GlobalObjectId.TryParse(change.id, out GlobalObjectId id) ? GlobalObjectId.GlobalObjectIdentifierToObjectSlow(id) : null;
        }

        void Remember()
        {
            SessionState.SetString(SessionKey, JsonUtility.ToJson(changes));
            MarksChanged?.Invoke();
        }
    }
}
