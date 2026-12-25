using FrameBlast.Combat;
using UnityEngine;

namespace FrameBlast.Photography
{
    /// <summary>
    /// 飛んでいる写真の紙。撮った絵を映し、回りながら、風でしなる。
    /// 絵が見えるように、いつもカメラの方へ少し傾ける。弾（Projectile）と一緒に置く。
    /// </summary>
    public class PhotoPaper : MonoBehaviour
    {
        static readonly int PictureId = Shader.PropertyToID("_Picture");
        static readonly int PictureAreaId = Shader.PropertyToID("_PictureArea");
        static readonly int ElementColorId = Shader.PropertyToID("_ElementColor");
        static readonly int BendId = Shader.PropertyToID("_Bend");
        static readonly int PhaseId = Shader.PropertyToID("_Phase");

        /// <summary>紙の中の、絵の横 ÷ 縦（材質のふちの太さに合わせる）</summary>
        const float PictureAspect = 1.5f;

        [Tooltip("紙のメッシュ")]
        [SerializeField] Renderer sheet;
        [Tooltip("飛んでいるときの大きさ（紙の縦、m）")]
        [SerializeField, Min(0.01f)] float size = 0.5f;
        [Tooltip("手元を離れてから、その大きさになるまでの時間（秒）")]
        [SerializeField, Min(0.01f)] float growTime = 0.14f;
        [Tooltip("回る速さ（度/秒）")]
        [SerializeField] float spinSpeed = 620f;
        [Tooltip("回りながら傾きが揺れる幅（度）")]
        [SerializeField, Range(0f, 60f)] float wobble = 16f;
        [Tooltip("曲がるときに、内側へ傾く強さ")]
        [SerializeField, Min(0f)] float bank = 0.35f;
        [Tooltip("しなる大きさ")]
        [SerializeField, Range(0f, 0.5f)] float bend = 0.16f;

        MaterialPropertyBlock block;
        Photo photo;
        Camera view;
        Vector3 lastDirection;
        Vector3 lean;
        float spinSide = 1f;
        float spin;
        float phase;
        float age;

        /// <summary>写真を映す。絵はこの紙が持ち主になり、消えるときに一緒に消す</summary>
        public void Show(Photo photo, bool spinLeft)
        {
            this.photo = photo;
            view = Camera.main;
            spinSide = spinLeft ? -1f : 1f;
            spin = Random.Range(-20f, 20f);
            phase = Random.Range(0f, 10f);
            lastDirection = transform.forward;

            block = new MaterialPropertyBlock();
            if (photo.Image != null)
            {
                block.SetTexture(PictureId, photo.Image);
                block.SetVector(PictureAreaId, CenterArea((float)photo.Image.width / photo.Image.height));
            }
            block.SetColor(ElementColorId, ElementColors.For(photo.Element));
            Pose(0f);
        }

        void LateUpdate()
        {
            if (photo == null) return;
            age += Time.deltaTime;
            Pose(Time.deltaTime);
        }

        void OnDestroy() => photo?.ReleaseImage();

        void Pose(float deltaTime)
        {
            Vector3 direction = transform.forward;
            if (deltaTime > 0f)
            {
                Vector3 turn = (direction - lastDirection) / deltaTime;
                lean = Vector3.Lerp(lean, Vector3.ClampMagnitude(turn * bank, 1f), 1f - Mathf.Exp(-12f * deltaTime));
                lastDirection = direction;
                spin += spinSpeed * spinSide * deltaTime;
            }

            Vector3 toCamera = view != null ? (view.transform.position - transform.position).normalized : -direction;
            Vector3 normal = (toCamera * 0.75f + Vector3.up * 0.55f + lean).normalized;
            Vector3 along = Vector3.ProjectOnPlane(Vector3.up, normal);
            float sway = Mathf.Sin(age * 17f + phase) * wobble;
            Quaternion facing = Quaternion.LookRotation(-normal, along.sqrMagnitude > 0.001f ? along : Vector3.up);
            sheet.transform.rotation = facing * Quaternion.Euler(sway, sway * 0.6f, spin);

            float grown = Mathf.Clamp01(age / growTime);
            sheet.transform.localScale = Vector3.one * (size * Mathf.Lerp(0.35f, 1f, grown * (2f - grown)));

            block.SetFloat(BendId, bend * Mathf.Lerp(0.4f, 1f, Mathf.Abs(Mathf.Sin(age * 11f + phase))));
            block.SetFloat(PhaseId, age * 14f + phase);
            sheet.SetPropertyBlock(block);
        }

        /// <summary>絵の中央を、紙の形に合わせて切り取る範囲（幅・高さ・左・下）</summary>
        static Vector4 CenterArea(float aspect)
        {
            float width = Mathf.Min(1f, PictureAspect / aspect);
            float height = Mathf.Min(1f, aspect / PictureAspect);
            return new Vector4(width, height, (1f - width) * 0.5f, (1f - height) * 0.5f);
        }
    }
}
