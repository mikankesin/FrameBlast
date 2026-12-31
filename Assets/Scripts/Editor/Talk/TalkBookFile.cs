using System.IO;

namespace FrameBlast.EditorTools
{
    /// <summary>表のファイルの読み書き。Excel で開いたままでも読める</summary>
    static class TalkBookFile
    {
        /// <summary>最後に保存した時刻。ファイルがなければ 0</summary>
        public static long TicksOf(string path) => File.Exists(path) ? File.GetLastWriteTimeUtc(path).Ticks : 0;

        public static byte[] Read(string path)
        {
            using FileStream file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            using MemoryStream bytes = new MemoryStream();
            file.CopyTo(bytes);
            return bytes.ToArray();
        }

        public static void Write(string path, byte[] bytes)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllBytes(path, bytes);
        }
    }
}
