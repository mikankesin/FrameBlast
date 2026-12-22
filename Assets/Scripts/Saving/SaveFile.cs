using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace FrameBlast.Saving
{
    /// <summary>
    /// セーブのファイルを読み書きする。
    /// ・別の名前で書き終えてから入れ替えるので、書いている途中で落ちても前のセーブが残る
    /// ・1 つ前のセーブも残しておき、新しいほうが読めなければ、そちらを使う
    /// ・読めなかったファイルは、消さずに別の名前でとっておく
    /// </summary>
    public class SaveFile
    {
        readonly string path;
        readonly string backupPath;
        readonly string workPath;

        /// <summary>壊れているなどで、読めなかったファイルがあったか</summary>
        public bool HadUnreadable { get; private set; }

        public SaveFile(string folder)
        {
            Directory.CreateDirectory(folder);
            path = Path.Combine(folder, "save.json");
            backupPath = Path.Combine(folder, "save_previous.json");
            workPath = Path.Combine(folder, "save_writing.json");
        }

        /// <summary>書く。書けなければ例外を出す。別のスレッドから呼んでもよい</summary>
        public void Write(string json)
        {
            using (FileStream stream = new FileStream(workPath, FileMode.Create, FileAccess.Write))
            {
                byte[] bytes = Encoding.UTF8.GetBytes(json);
                stream.Write(bytes, 0, bytes.Length);
                stream.Flush(true);
            }
            if (File.Exists(path)) File.Replace(workPath, path, backupPath);
            else File.Move(workPath, path);
        }

        /// <summary>読む。セーブがなければ null。ファイルを開けないときは例外を出す</summary>
        public SaveData Read() => Read(path) ?? Read(backupPath);

        SaveData Read(string file)
        {
            if (!File.Exists(file)) return null;
            string problem;
            try
            {
                SaveData data = JsonUtility.FromJson<SaveData>(File.ReadAllText(file, Encoding.UTF8));
                if (data != null && data.version >= 1 && data.version <= SaveData.CurrentVersion) return data;
                problem = data == null ? "中身が空" : $"バージョン {data.version} には対応していない";
            }
            catch (ArgumentException exception)
            {
                problem = exception.Message;
            }

            HadUnreadable = true;
            string kept = UnusedName(file);
            File.Move(file, kept);
            Debug.LogWarning($"[Save] セーブを読めませんでした（{problem}）。{kept} に残してあります");
            return null;
        }

        /// <summary>読めなかった file をとっておくための、まだ使っていない名前</summary>
        static string UnusedName(string file)
        {
            string start = Path.Combine(Path.GetDirectoryName(file), $"{Path.GetFileNameWithoutExtension(file)}_unreadable_{DateTime.Now:yyyyMMdd_HHmmss}");
            string name = start + ".json";
            for (int i = 2; File.Exists(name); i++) name = $"{start}_{i}.json";
            return name;
        }
    }
}
