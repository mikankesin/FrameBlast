using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace FrameBlast.EditorTools
{
    /// <summary>仕掛けに飾る見本の写真を、エディターで撮る</summary>
    static class ReferencePhoto
    {
        const int Width = 810;
        const int Height = 540;
        /// <summary>明るさが落ち着くまで描く回数</summary>
        const int WarmUpFrames = 24;
        public const string DefaultFolder = "Assets/Art/Gimmicks/Photos";

        /// <summary>position から rotation の向きに撮って、path（Assets/….png）に保存する。もうあれば上書きする</summary>
        public static Texture2D Take(Vector3 position, Quaternion rotation, float fieldOfView, string path)
        {
            GameObject holder = new GameObject("ReferencePhotoCamera") { hideFlags = HideFlags.HideAndDontSave };
            RenderTexture target = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            Texture2D image = new Texture2D(Width, Height, TextureFormat.RGB24, false);
            try
            {
                Camera camera = holder.AddComponent<Camera>();
                holder.AddComponent<HDAdditionalCameraData>().antialiasing = HDAdditionalCameraData.AntialiasingMode.TemporalAntialiasing;
                holder.transform.SetPositionAndRotation(position, rotation);
                camera.fieldOfView = fieldOfView;
                camera.nearClipPlane = 0.05f;
                camera.farClipPlane = 1000f;
                camera.targetTexture = target;
                for (int i = 0; i < WarmUpFrames; i++) camera.Render();

                RenderTexture before = RenderTexture.active;
                RenderTexture.active = target;
                image.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
                image.Apply();
                RenderTexture.active = before;

                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllBytes(path, image.EncodeToPNG());
            }
            finally
            {
                Object.DestroyImmediate(holder);
                Object.DestroyImmediate(image);
                target.Release();
                Object.DestroyImmediate(target);
            }
            AssetDatabase.ImportAsset(path);
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
    }
}
