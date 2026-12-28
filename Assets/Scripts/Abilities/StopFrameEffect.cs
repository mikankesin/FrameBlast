using UnityEngine;

namespace FrameBlast.Abilities
{
    /// <summary>
    /// 写真で止まっているものを囲む、光る写真の枠。いつもカメラの方を向く。
    /// 終わりが近づくと点滅して、また動き出すことを知らせる。
    /// </summary>
    public class StopFrameEffect : MonoBehaviour
    {
        static readonly int ColorId = Shader.PropertyToID("_Color");

        [SerializeField] Renderer line;
        [SerializeField, ColorUsage(true, true)] Color color = new Color(1f, 1.6f, 1.8f, 1f);
        [Tooltip("体の大きさに対する、枠の大きさ")]
        [SerializeField, Min(1f)] float margin = 1.25f;
        [Tooltip("枠の横 ÷ 縦の範囲。細長い相手でも、写真らしい形にする")]
        [SerializeField] Vector2 aspectRange = new Vector2(0.75f, 1.5f);
        [Tooltip("出るとき、大きな枠から縮んで決まるまでの時間（秒）")]
        [SerializeField, Min(0.01f)] float snapTime = 0.16f;
        [SerializeField, Min(1f)] float snapScale = 1.35f;
        [Tooltip("終わる前に点滅する時間（秒）")]
        [SerializeField, Min(0f)] float warningTime = 1f;
        [Tooltip("消えるのにかかる時間（秒）")]
        [SerializeField, Min(0.01f)] float fadeTime = 0.2f;

        MaterialPropertyBlock block;
        Transform view;
        Vector3 center;
        Vector3 size;
        float reach;
        float startTime;
        float endTime;
        int startFrame;

        /// <summary>body を、time 秒の間囲む</summary>
        public void Show(Bounds body, float time)
        {
            block = new MaterialPropertyBlock();
            Camera main = Camera.main;
            view = main != null ? main.transform : transform;
            center = body.center;
            float height = body.size.y;
            float width = Mathf.Max(body.size.x, body.size.z);
            // 短い方を伸ばして、写真の形にする
            float aspect = Mathf.Clamp(width / Mathf.Max(0.01f, height), aspectRange.x, aspectRange.y);
            height = Mathf.Max(height, width / aspect);
            size = new Vector3(height * aspect, height, 1f) * margin;
            reach = Mathf.Max(body.extents.x, body.extents.z);
            startTime = Time.time;
            endTime = Time.time + time;
            startFrame = Time.frameCount;
            Paint(0f);
        }

        /// <summary>すぐに消し始める（倒れたときなど）</summary>
        public void Hide() => endTime = Mathf.Min(endTime, Time.time);

        void LateUpdate()
        {
            // 撮ったフレームに出すと、撮った写真に枠が写ってしまう
            if (Time.frameCount == startFrame) return;
            float left = endTime - Time.time;
            if (left <= -fadeTime)
            {
                Destroy(gameObject);
                return;
            }

            Vector3 toView = view.position - center;
            // 体に隠れないように、少しカメラの側に出す。近づきすぎたら、カメラの手前までにする
            transform.position = center + toView.normalized * Mathf.Min(reach, toView.magnitude * 0.6f);
            transform.rotation = Quaternion.LookRotation(-toView, Vector3.up);
            float snap = Mathf.Clamp01((Time.time - startTime) / snapTime);
            transform.localScale = size * Mathf.Lerp(snapScale, 1f, 1f - (1f - snap) * (1f - snap));

            float alpha = snap;
            if (left < 0f) alpha = 1f + left / fadeTime;
            else if (left < warningTime) alpha = 0.25f + 0.75f * Mathf.PingPong(left * 5f, 1f);
            Paint(alpha);
        }

        void Paint(float alpha)
        {
            line.GetPropertyBlock(block);
            block.SetColor(ColorId, new Color(color.r, color.g, color.b, color.a * alpha));
            line.SetPropertyBlock(block);
        }
    }
}
