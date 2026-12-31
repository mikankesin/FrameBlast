using System;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace FrameBlast.EditorTools
{
    /// <summary>
    /// パソコン版の Google ドライブに置いたファイルの、ブラウザーでの場所を調べる。
    /// ドライブは、ファイルの別の流れ（user.drive.id）に id を入れている。FileStream では開けないので、Windows の機能で開く。
    /// </summary>
    static class GoogleDriveFile
    {
        const uint GenericRead = 0x80000000;

        /// <summary>スプレッドシートの URL。ドライブに置いていないか、まだ送り終わっていなければ null</summary>
        public static string SheetUrl(string path)
        {
#if UNITY_EDITOR_WIN
            using SafeFileHandle handle = CreateFile(path.Replace('/', '\\') + ":user.drive.id", GenericRead, FileShare.ReadWrite, IntPtr.Zero, FileMode.Open, 0, IntPtr.Zero);
            if (handle.IsInvalid) return null;
            byte[] buffer = new byte[256];
            if (!ReadFile(handle, buffer, buffer.Length, out int length, IntPtr.Zero)) return null;
            string id = System.Text.Encoding.UTF8.GetString(buffer, 0, length).Trim('\0', '\r', '\n', ' ');
            // 送り終わるまでは、「local」で始まる仮の id が入っている
            return id.Length == 0 || id.StartsWith("local") ? null : $"https://docs.google.com/spreadsheets/d/{id}/edit";
#else
            return null;
#endif
        }

#if UNITY_EDITOR_WIN
        [DllImport("kernel32.dll", EntryPoint = "CreateFileW", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern SafeFileHandle CreateFile(string path, uint access, FileShare share, IntPtr security, FileMode mode, uint flags, IntPtr template);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool ReadFile(SafeFileHandle handle, byte[] buffer, int size, out int length, IntPtr overlapped);
#endif
    }
}
