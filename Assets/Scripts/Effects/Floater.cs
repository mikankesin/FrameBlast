using UnityEngine;

namespace FrameBlast.Effects
{
    /// <summary>宙に浮いて、ゆっくり回りながら上下にゆれるもの（浮いた石など）</summary>
    public class Floater : MonoBehaviour
    {
        [Tooltip("上下にゆれる幅（m）")]
        [SerializeField, Min(0f)] float height = 0.12f;
        [Tooltip("1 回ゆれるのにかかる時間（秒）")]
        [SerializeField, Min(0.1f)] float period = 4f;
        [Tooltip("回る速さ（度/秒）")]
        [SerializeField] float spinSpeed = 8f;

        Vector3 origin;
        float phase;

        void Awake()
        {
            origin = transform.localPosition;
            // 近くのものが、そろって動かないようにする
            phase = Random.value * Mathf.PI * 2f;
        }

        void Update()
        {
            transform.localPosition = origin + Vector3.up * (Mathf.Sin(Time.time * Mathf.PI * 2f / period + phase) * height);
            transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
        }
    }
}
