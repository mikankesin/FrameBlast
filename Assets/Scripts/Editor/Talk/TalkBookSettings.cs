using System.IO;
using UnityEditor;
using UnityEngine;

namespace FrameBlast.EditorTools
{
    /// <summary>会話の表を置いた場所。パソコンごとに違うので、UserSettings に残す（Git には入らない）</summary>
    [FilePath("UserSettings/TalkBook.asset", FilePathAttribute.Location.ProjectFolder)]
    sealed class TalkBookSettings : ScriptableSingleton<TalkBookSettings>
    {
        const string DefaultPath = "Docs/会話.xlsx";

        [SerializeField] string bookPath = DefaultPath;
        /// <summary>最後に取り込んだ表の、保存した時刻</summary>
        [SerializeField] long importedTicks;

        public string BookPath => Path.GetFullPath(string.IsNullOrEmpty(bookPath) ? DefaultPath : bookPath);
        public long ImportedTicks => importedTicks;

        public void SetBook(string path)
        {
            bookPath = path;
            importedTicks = 0;
            Save(true);
        }

        public void MarkImported(long ticks)
        {
            importedTicks = ticks;
            Save(true);
        }
    }
}
