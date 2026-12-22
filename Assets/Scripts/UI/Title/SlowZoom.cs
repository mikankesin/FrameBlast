using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>背景の絵を、ゆっくり寄ったり引いたりさせる</summary>
    public class SlowZoom : MonoBehaviour
    {
        [Tooltip("いちばん寄ったときの大きさ")]
        [SerializeField, Min(1f)] float maxScale = 1.08f;
        [Tooltip("寄って、元に戻るまでの時間（秒）")]
        [SerializeField, Min(1f)] float period = 60f;

        void Update()
        {
            float wave = 0.5f - 0.5f * Mathf.Cos(Time.unscaledTime / period * 2f * Mathf.PI);
            transform.localScale = Vector3.one * Mathf.Lerp(1f, maxScale, wave);
        }
    }
}
