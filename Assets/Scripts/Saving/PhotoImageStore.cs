using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using FrameBlast.Photography;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace FrameBlast.Saving
{
    /// <summary>
    /// 写真の絵を、1 枚ずつ画像ファイルにして残す。
    /// 遊んでいる間は、画面が止まらないように、絵の読み出しと書き込みを裏で進める。
    /// </summary>
    public class PhotoImageStore
    {
        const int JpgQuality = 90;

        readonly string folder;
        /// <summary>ファイルにした（している途中の）絵</summary>
        readonly HashSet<string> stored = new HashSet<string>();
        readonly Dictionary<string, Task> writes = new Dictionary<string, Task>();
        int readbacks;

        public PhotoImageStore(string folder)
        {
            this.folder = folder;
            Directory.CreateDirectory(folder);
        }

        /// <summary>絵を、裏でファイルにする。もうしてあれば何もせずに false</summary>
        public bool Store(PhotoPicture picture)
        {
            if (picture == null || picture.Original == null || !stored.Add(picture.Id)) return false;

            string id = picture.Id;
            int width = picture.Original.width;
            int height = picture.Original.height;
            readbacks++;
            AsyncGPUReadback.Request(picture.Original, 0, TextureFormat.RGBA32, request =>
            {
                readbacks--;
                if (request.hasError)
                {
                    // 読み出す前に写真がなくなったとき。まだあれば、次のセーブでやり直す
                    stored.Remove(id);
                    return;
                }
                byte[] pixels = request.GetData<byte>().ToArray();
                writes[id] = Task.Run(() => File.WriteAllBytes(PathOf(id), Encode(pixels, width, height)));
            });
            return true;
        }

        /// <summary>絵を、その場でファイルにする（ゲームを終えるとき）</summary>
        public void StoreNow(PhotoPicture picture)
        {
            if (picture == null || picture.Original == null || stored.Contains(picture.Id)) return;

            RenderTexture image = picture.Original;
            RenderTexture previous = RenderTexture.active;
            Texture2D copy = new Texture2D(image.width, image.height, TextureFormat.RGBA32, false);
            RenderTexture.active = image;
            copy.ReadPixels(new Rect(0f, 0f, image.width, image.height), 0, 0);
            RenderTexture.active = previous;
            byte[] jpg = copy.EncodeToJPG(JpgQuality);
            UnityEngine.Object.Destroy(copy);

            File.WriteAllBytes(PathOf(picture.Id), jpg);
            stored.Add(picture.Id);
        }

        /// <summary>裏で進めている分が終わったか。書けなかった絵があれば例外を出す（次の Store でやり直せる）</summary>
        public bool IsFinished()
        {
            if (readbacks > 0) return false;
            foreach (Task write in writes.Values) if (!write.IsCompleted) return false;

            Exception error = null;
            foreach (KeyValuePair<string, Task> write in writes)
            {
                if (!write.Value.IsFaulted) continue;
                stored.Remove(write.Key);
                error = write.Value.Exception.InnerException;
            }
            writes.Clear();
            if (error != null) throw new IOException("写真の絵を書けませんでした", error);
            return true;
        }

        /// <summary>裏で進めている分が終わるまで待つ</summary>
        public void WaitUntilFinished()
        {
            if (readbacks > 0) AsyncGPUReadback.WaitAllRequests();
            foreach (Task write in writes.Values) ((IAsyncResult)write).AsyncWaitHandle.WaitOne();
            IsFinished();
        }

        /// <summary>残しておいた絵を読む。ファイルがなければ null</summary>
        public PhotoPicture Load(string id)
        {
            if (string.IsNullOrEmpty(id) || !File.Exists(PathOf(id))) return null;

            PhotoPicture picture = null;
            Texture2D loaded = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (loaded.LoadImage(File.ReadAllBytes(PathOf(id))))
            {
                RenderTexture image = PhotoImageRecorder.CreateImage(loaded.width, loaded.height);
                Graphics.Blit(loaded, image);
                image.GenerateMips();
                picture = new PhotoPicture(image, id);
                stored.Add(id);
            }
            UnityEngine.Object.Destroy(loaded);
            return picture;
        }

        /// <summary>keep にない絵のファイルを消す。別のスレッドから呼んでもよい</summary>
        public void DeleteExcept(HashSet<string> keep)
        {
            foreach (string file in Directory.GetFiles(folder, "*.jpg"))
            {
                if (!keep.Contains(Path.GetFileNameWithoutExtension(file))) File.Delete(file);
            }
        }

        string PathOf(string id) => Path.Combine(folder, id + ".jpg");

        static byte[] Encode(byte[] pixels, int width, int height)
        {
            return ImageConversion.EncodeArrayToJPG(pixels, GraphicsFormat.R8G8B8A8_SRGB, (uint)width, (uint)height, 0, JpgQuality);
        }
    }
}
