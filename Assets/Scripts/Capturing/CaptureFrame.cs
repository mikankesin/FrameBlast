using UnityEngine;

namespace FrameBlast.Capturing
{
    /// <summary>
    /// 使い捨てカメラで撮った相手を囲む、光の枠。中に写真の絵を出すと、そのまま 1 枚の写真になる。
    /// いつもカメラの方を向く。動きは、付いている演出（CapturedPhotoEffect・EscapedFrameEffect）が決める。
    /// </summary>
    public class CaptureFrame : MonoBehaviour
    {
        /// <summary>絵の横 ÷ 縦</summary>
        const float Aspect = 1.5f;
        /// <summary>相手の大きさに対する、枠の大きさ</summary>
        const float Margin = 1.3f;
        /// <summary>画面の縦に対する、枠の縦の大きさの範囲。遠い相手でも見えて、近い相手でも画面をふさがないように</summary>
        const float MinViewHeight = 0.26f;
        const float MaxViewHeight = 0.62f;
        /// <summary>カメラから相手までの、どこに出すか（0〜1）。相手より手前に出す</summary>
        const float Depth = 0.7f;

        static readonly int ColorId = Shader.PropertyToID("_Color");
        static readonly int TextureId = Shader.PropertyToID("_MainTex");
        static readonly int TextureAreaId = Shader.PropertyToID("_MainTex_ST");
        static MaterialPropertyBlock block;

        [Tooltip("光る枠の線")]
        [SerializeField] Renderer line;
        [Tooltip("写真の白いふち")]
        [SerializeField] Renderer paper;
        [Tooltip("写真の絵")]
        [SerializeField] Renderer picture;
        [Tooltip("絵の上に重ねる白い光")]
        [SerializeField] Renderer flash;

        Camera view;
        /// <summary>画面の縦に対する、囲んだときの枠の大きさ</summary>
        float viewHeight;

        /// <summary>枠の縦の大きさ（m）。動かすときの元の大きさにする</summary>
        public float Height { get; private set; }
        /// <summary>画面の中での傾き（度）</summary>
        public float Roll { get; set; }

        /// <summary>画面の上で subject を囲む大きさと位置にする</summary>
        public void Surround(Camera camera, Bounds subject)
        {
            view = camera;
            float distance = DistanceTo(subject.center);
            float wanted = Mathf.Max(subject.size.y, Mathf.Max(subject.size.x, subject.size.z) / Aspect) * Margin;
            viewHeight = Mathf.Clamp(wanted / ViewHeightAt(distance), MinViewHeight, MaxViewHeight);
            Height = viewHeight * ViewHeightAt(distance * Depth);
            MoveTo(subject.center);
            SetScale(1f);
        }

        /// <summary>subject と重なって見える位置に動かす</summary>
        public void MoveTo(Vector3 subject)
        {
            transform.position = Vector3.Lerp(view.transform.position, subject, Depth);
            FaceCamera();
        }

        /// <summary>大きさ（1 で、相手をちょうど囲む）</summary>
        public void SetScale(float scale) => transform.localScale = Vector3.one * (Height * scale);

        /// <summary>画面をふさがない範囲で、できるだけ scale に近い大きさ</summary>
        public float LimitScale(float scale) => Mathf.Min(scale, MaxViewHeight / viewHeight);

        /// <summary>写真の絵を、今の枠の中に見えている所だけにする。枠が、景色をそのまま切り取ったように見える</summary>
        public void SetPicture(Texture image)
        {
            Vector3 center = view.WorldToViewportPoint(transform.position);
            float height = Mathf.Min(1f, Height / ViewHeightAt(center.z));
            float width = Mathf.Min(1f, height * Aspect / view.aspect);
            float x = Mathf.Clamp(center.x - width * 0.5f, 0f, 1f - width);
            float y = Mathf.Clamp(center.y - height * 0.5f, 0f, 1f - height);

            block ??= new MaterialPropertyBlock();
            picture.GetPropertyBlock(block);
            block.SetTexture(TextureId, image);
            block.SetVector(TextureAreaId, new Vector4(width, height, x, y));
            picture.SetPropertyBlock(block);
        }

        public void SetLine(Color color) => SetColor(line, color);

        /// <summary>写真（ふちと絵）の濃さ</summary>
        public void SetPhotoAlpha(float alpha)
        {
            SetColor(paper, new Color(1f, 1f, 1f, alpha));
            SetColor(picture, new Color(1f, 1f, 1f, alpha));
        }

        public void SetFlashAlpha(float alpha) => SetColor(flash, new Color(1f, 1f, 1f, alpha));

        /// <summary>全部見えなくする</summary>
        public void Hide()
        {
            SetLine(Color.clear);
            SetPhotoAlpha(0f);
            SetFlashAlpha(0f);
        }

        void LateUpdate()
        {
            if (view != null) FaceCamera();
        }

        void FaceCamera()
        {
            transform.rotation = view.transform.rotation * Quaternion.Euler(0f, 0f, Roll);
        }

        float DistanceTo(Vector3 point) => Mathf.Max(0.5f, view.WorldToViewportPoint(point).z);

        /// <summary>カメラから distance 離れた所で、画面の縦に入る長さ（m）</summary>
        float ViewHeightAt(float distance) => 2f * distance * Mathf.Tan(view.fieldOfView * 0.5f * Mathf.Deg2Rad);

        static void SetColor(Renderer target, Color color)
        {
            target.enabled = color.a > 0f;
            block ??= new MaterialPropertyBlock();
            target.GetPropertyBlock(block);
            block.SetColor(ColorId, color);
            target.SetPropertyBlock(block);
        }
    }
}
