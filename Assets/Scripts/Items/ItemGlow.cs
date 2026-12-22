using UnityEngine;

namespace FrameBlast.Items
{
    /// <summary>
    /// 落ちているアイテムの光。中心のきらめき・立ちのぼる光・地面の光の輪・舞う粒でできている。
    /// 色は珍しさで変わる。遠くにあるときは描かない。
    /// </summary>
    public class ItemGlow : MonoBehaviour
    {
        static readonly int ColorId = Shader.PropertyToID("_Color");

        [Tooltip("中心のきらめき。いつもカメラを向く")]
        [SerializeField] Transform core;
        [Tooltip("立ちのぼる光。まっすぐ立ったまま、カメラを向く")]
        [SerializeField] Transform beam;
        [Tooltip("地面の光の輪")]
        [SerializeField] Transform halo;
        [SerializeField] ParticleSystem sparkles;
        [Tooltip("色を付ける Renderer と、その明るさ（同じ順番）")]
        [SerializeField] Renderer[] tinted;
        [SerializeField] float[] brightness;

        [Header("動き")]
        [Tooltip("上下にゆれる幅（m）")]
        [SerializeField, Min(0f)] float bobHeight = 0.06f;
        [Tooltip("またたく強さ")]
        [SerializeField, Range(0f, 0.5f)] float pulse = 0.14f;
        [Tooltip("1 秒あたりの、ゆれとまたたきの速さ")]
        [SerializeField, Min(0f)] float speed = 2.2f;
        [Tooltip("この距離より遠いときは描かない（m）")]
        [SerializeField, Min(1f)] float visibleDistance = 90f;

        Vector3 coreScale;
        MaterialPropertyBlock block;
        Camera viewCamera;
        float centerHeight;
        float phase;
        bool flying;
        bool visible = true;

        void Awake()
        {
            coreScale = core.localScale;
            phase = Random.value * 10f;
        }

        /// <summary>落ちている状態で光らせる</summary>
        public void Show(Color color, float height)
        {
            centerHeight = height;
            flying = false;
            transform.localPosition = Vector3.zero;
            transform.localScale = Vector3.one;
            beam.gameObject.SetActive(true);
            halo.gameObject.SetActive(true);
            if (!sparkles.isEmitting) sparkles.Play();

            if (block == null) block = new MaterialPropertyBlock();
            for (int i = 0; i < tinted.Length; i++)
            {
                block.SetColor(ColorId, color * brightness[i]);
                tinted[i].SetPropertyBlock(block);
            }
        }

        /// <summary>飛んでいる間（拾われた・敵から飛び出した）の位置と大きさ</summary>
        public void Fly(Vector3 center, float scale)
        {
            if (!flying)
            {
                flying = true;
                SetVisible(true);
                beam.gameObject.SetActive(false);
                halo.gameObject.SetActive(false);
                sparkles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
            core.position = center;
            core.localScale = coreScale * scale;
        }

        void LateUpdate()
        {
            if (viewCamera == null) viewCamera = Camera.main;
            if (viewCamera == null) return;

            Transform view = viewCamera.transform;
            core.rotation = view.rotation;
            if (flying) return;

            Vector3 toCamera = view.position - transform.position;
            SetVisible(toCamera.sqrMagnitude < visibleDistance * visibleDistance);
            if (!visible) return;

            float wave = Mathf.Sin((Time.time + phase) * speed);
            core.position = transform.position + Vector3.up * (centerHeight + wave * bobHeight);
            core.localScale = coreScale * (1f + wave * pulse);

            toCamera.y = 0f;
            if (toCamera.sqrMagnitude > 0.001f) beam.rotation = Quaternion.LookRotation(-toCamera);
        }

        void SetVisible(bool value)
        {
            if (visible == value) return;
            visible = value;
            foreach (Renderer r in tinted) r.enabled = value;
        }
    }
}
