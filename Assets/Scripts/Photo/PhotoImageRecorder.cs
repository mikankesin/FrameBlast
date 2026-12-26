using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace FrameBlast.Photography
{
    /// <summary>シャッターを切った瞬間の画面を、写真の画像にする。画像は Photo が持ち、手札からなくなると消える</summary>
    public class PhotoImageRecorder : MonoBehaviour
    {
        [Tooltip("画像の縦の大きさ（ピクセル）。横は画面の比率で決まる")]
        [SerializeField, Range(90, 1080)] int imageHeight = 540;
        [Tooltip("写真を不透明にそろえるシェーダー（FrameBlast/OpaqueAlpha）")]
        [SerializeField] Shader opaqueAlphaShader;

        readonly PhotoImagePass pass = new PhotoImagePass();
        CustomPassVolume volume;
        Material opaqueAlpha;

        void Awake()
        {
            // RegisterGlobalCustomPass では登録しない。製品用のビルドの HDRP は、Volume の処理がないと、
            // 仕上げの絵を画面に直接描いてしまい、写し取る元の絵が残らない（写真が真っ白になる）
            volume = gameObject.AddComponent<CustomPassVolume>();
            // ブルームや色の調整が終わったあとの、見えているとおりの画面を写す
            volume.injectionPoint = CustomPassInjectionPoint.AfterPostProcess;
            volume.customPasses.Add(pass);
            opaqueAlpha = CoreUtils.CreateEngineMaterial(opaqueAlphaShader);
            pass.OpaqueAlpha = opaqueAlpha;
        }

        void OnDestroy() => CoreUtils.Destroy(opaqueAlpha);

        void OnEnable() => volume.enabled = true;

        void OnDisable() => volume.enabled = false;

        /// <summary>今のフレームの画面を写す画像を作る。中身は、このフレームを描き終わったときに入る</summary>
        public RenderTexture Record(Camera camera)
        {
            int width = Mathf.Max(1, Mathf.RoundToInt(imageHeight * camera.aspect));
            RenderTexture image = CreateImage(width, imageHeight);
            volume.targetCamera = camera;
            pass.Request(camera, image);
            return image;
        }

        /// <summary>写真の絵を入れる、空の画像を作る</summary>
        public static RenderTexture CreateImage(int width, int height)
        {
            RenderTexture image = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB)
            {
                name = "Photo",
                useMipMap = true,
                autoGenerateMips = false,
                filterMode = FilterMode.Trilinear,
                wrapMode = TextureWrapMode.Clamp,
            };
            image.Create();
            return image;
        }
    }
}
