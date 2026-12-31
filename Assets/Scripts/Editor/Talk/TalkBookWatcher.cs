using System;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;

namespace FrameBlast.EditorTools
{
    /// <summary>
    /// 会話の表が保存されたら、自動で取り込む。再生中でも入るので、もう一度話しかければ新しいセリフになる。
    /// Google ドライブに置くと、ファイルを調べるのに時間がかかることがあるため、別のスレッドで調べる。
    /// </summary>
    [InitializeOnLoad]
    static class TalkBookWatcher
    {
        /// <summary>調べる間隔（秒）</summary>
        const double Interval = 2.0;
        /// <summary>書いている途中などで読めなかったときに、やり直す回数</summary>
        const int MaxRetries = 5;

        static double nextTime;
        static Task<(long ticks, byte[] bytes)> loading;
        static int retries;

        static TalkBookWatcher()
        {
            EditorApplication.update += Update;
        }

        static void Update()
        {
            if (loading != null)
            {
                if (loading.IsCompleted) Finish();
                return;
            }
            if (EditorApplication.timeSinceStartup < nextTime || EditorApplication.isCompiling || BuildPipeline.isBuildingPlayer) return;
            nextTime = EditorApplication.timeSinceStartup + Interval;
            string path = TalkBookSettings.instance.BookPath;
            long imported = TalkBookSettings.instance.ImportedTicks;
            loading = Task.Run(() => Load(path, imported));
        }

        static (long, byte[]) Load(string path, long imported)
        {
            long ticks = TalkBookFile.TicksOf(path);
            return ticks == 0 || ticks == imported ? (ticks, null) : (ticks, TalkBookFile.Read(path));
        }

        static void Finish()
        {
            Task<(long ticks, byte[] bytes)> done = loading;
            loading = null;
            try
            {
                (long ticks, byte[] bytes) = done.GetAwaiter().GetResult();
                if (bytes == null) return;
                TalkBook.Import(bytes);
                // 間違いがあっても、次に保存されるまでは同じことを何度も言わない
                TalkBookSettings.instance.MarkImported(ticks);
                retries = 0;
            }
            catch (Exception exception)
            {
                if (++retries != MaxRetries) return;
                Debug.LogError($"[会話] 表を読めませんでした：{TalkBookSettings.instance.BookPath}\n{exception.Message}");
            }
        }
    }
}
