using DG.Tweening;
using UnityEngine;

namespace FrameBlast.Gimmicks
{
    /// <summary>飾ってある写真。飛んでいる写真の紙と同じ見た目（FrameBlast/PhotoPaper）で、まっすぐに見せる</summary>
    [RequireComponent(typeof(Renderer))]
    public class GimmickPhotoFrame : MonoBehaviour
    {
        static readonly int PictureId = Shader.PropertyToID("_Picture");
        static readonly int PictureAreaId = Shader.PropertyToID("_PictureArea");

        static readonly int BrightnessId = Shader.PropertyToID("_Brightness");

        const float FlashTime = 1.3f;
        const float FlashSize = 0.28f;
        const float FlashLight = 3.4f;

        /// <summary>紙の中の、絵の横 ÷ 縦（材質のふちの太さに合わせる）</summary>
        const float PictureAspect = 1.5f;

        [Tooltip("始まりから飾っておく写真（見本）。空なら、写真が入るまで見えない")]
        [SerializeField] Texture picture;

        /// <summary>始まりから飾ってある写真（見本）。なければ null</summary>
        public Texture Picture => picture;

        Tween flash;

        void Awake() => Show(picture);

        void OnDestroy() => flash?.Kill(true);

        /// <summary>一度だけ明るくなって、大きくなる（「この絵を見て」と伝える）</summary>
        public void Flash()
        {
            Renderer sheet = GetComponent<Renderer>();
            float normal = sheet.sharedMaterial.GetFloat(BrightnessId);
            Vector3 size = transform.localScale;
            MaterialPropertyBlock block = new MaterialPropertyBlock();
            flash?.Complete();
            flash = DOVirtual.Float(1f, 0f, FlashTime, left =>
            {
                transform.localScale = size * (1f + FlashSize * left);
                sheet.GetPropertyBlock(block);
                block.SetFloat(BrightnessId, normal * Mathf.Lerp(1f, FlashLight, left));
                sheet.SetPropertyBlock(block);
            }).SetEase(Ease.InOutSine).SetLink(gameObject);
        }

        // エディターで見本を替えたら、すぐに見えるようにする
        void OnValidate() => Show(picture);

        /// <summary>image を飾る。null なら隠す</summary>
        public void Show(Texture image)
        {
            Renderer sheet = GetComponent<Renderer>();
            sheet.enabled = image != null;
            if (image == null) return;

            float aspect = (float)image.width / image.height;
            float width = Mathf.Min(1f, PictureAspect / aspect);
            float height = Mathf.Min(1f, aspect / PictureAspect);
            MaterialPropertyBlock block = new MaterialPropertyBlock();
            sheet.GetPropertyBlock(block);
            block.SetTexture(PictureId, image);
            block.SetVector(PictureAreaId, new Vector4(width, height, (1f - width) * 0.5f, (1f - height) * 0.5f));
            sheet.SetPropertyBlock(block);
        }
    }
}
