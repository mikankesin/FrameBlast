using UnityEngine;

namespace FrameBlast.Gimmicks
{
    /// <summary>写真を使える場所に出す、光の輪。いつもカメラの方を向き、PhotoBeat の拍子で明るくなる</summary>
    [RequireComponent(typeof(Renderer))]
    public class PhotoSpotMark : MonoBehaviour
    {
        static readonly int ColorId = Shader.PropertyToID("_Color");

        [SerializeField, ColorUsage(false, true)] Color color = new Color(1.2f, 0.85f, 0.35f);
        [Tooltip("輪の大きさ（m）")]
        [SerializeField, Min(0.1f)] float size = 2.4f;
        [Tooltip("離れていても見えるように、カメラからの距離にこれを掛けた大きさより小さくしない")]
        [SerializeField, Range(0f, 0.5f)] float sizeByDistance = 0.17f;
        [Tooltip("拍の頭で、これだけ広がる（割合）")]
        [SerializeField, Range(0f, 1f)] float swell = 0.18f;
        [Tooltip("撮ったばかりのときの明るさ（拍の間、拍の頭）")]
        [SerializeField] Vector2 strongLight = new Vector2(0.7f, 3f);
        [Tooltip("写真を選んでいるだけのときの明るさ（拍の間、拍の頭）")]
        [SerializeField] Vector2 softLight = new Vector2(0.25f, 0.9f);
        [Tooltip("的から、カメラの方へ離す距離（m）")]
        [SerializeField, Min(0f)] float forward = 0.8f;
        [SerializeField, Min(0.1f)] float fadeSpeed = 4f;

        Renderer ring;
        MaterialPropertyBlock block;
        IPhotoSpot spot;
        Transform viewer;
        bool isStrong;
        float shown;

        void Awake()
        {
            ring = GetComponent<Renderer>();
            block = new MaterialPropertyBlock();
            ring.enabled = false;
        }

        public void Show(IPhotoSpot shownSpot, Transform shownTo, bool strong)
        {
            // 別の場所に移るときは、消えたところから出し直す
            if (spot != shownSpot) shown = 0f;
            spot = shownSpot;
            viewer = shownTo;
            isStrong = strong;
        }

        public void Hide() => viewer = null;

        void LateUpdate()
        {
            shown = Mathf.MoveTowards(shown, viewer != null ? 1f : 0f, fadeSpeed * Time.deltaTime);
            Camera view = Camera.main;
            // 動いたあとの仕掛けは、シーンから消えていることもある
            bool isGone = spot == null || (spot is Object thing && thing == null);
            ring.enabled = shown > 0f && !isGone && view != null;
            if (!ring.enabled) return;

            if (viewer != null)
            {
                Vector3 point = spot.MarkPoint(viewer);
                transform.position = point + (view.transform.position - point).normalized * forward;
            }
            transform.rotation = Quaternion.LookRotation(transform.position - view.transform.position);

            float beat = PhotoBeat.Strength;
            Vector2 light = isStrong ? strongLight : softLight;
            float shownSize = Mathf.Max(size, Vector3.Distance(transform.position, view.transform.position) * sizeByDistance);
            transform.localScale = Vector3.one * (shownSize * (1f + swell * beat));
            block.SetColor(ColorId, color * (Mathf.Lerp(light.x, light.y, beat) * shown));
            ring.SetPropertyBlock(block);
        }
    }
}
