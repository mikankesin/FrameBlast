using UnityEngine;

namespace FrameBlast.Audio
{
    /// <summary>
    /// 音が割れるのを防ぐ。たくさんの音が重なって大きくなりすぎたときだけ、全体を一瞬下げて、すぐ戻す。
    /// 聞く側（AudioListener）と同じところに付ける。
    /// </summary>
    [RequireComponent(typeof(AudioListener))]
    public class SoundLimiter : MonoBehaviour
    {
        [Tooltip("これより大きくならないようにする（1 で割れ始める）")]
        [SerializeField, Range(0.5f, 1f)] float ceiling = 0.95f;
        [Tooltip("下げた音が、元に戻るまでの時間のめやす（秒）")]
        [SerializeField, Range(0.02f, 1f)] float releaseTime = 0.15f;

        float gain = 1f;
        float recovery;

        void OnEnable()
        {
            gain = 1f;
            recovery = 1f - Mathf.Exp(-1f / (releaseTime * AudioSettings.outputSampleRate));
        }

        /// <summary>音を作るスレッドから呼ばれる。Unity の機能は使えない</summary>
        void OnAudioFilterRead(float[] data, int channels)
        {
            for (int frame = 0; frame + channels <= data.Length; frame += channels)
            {
                float peak = 0f;
                for (int i = 0; i < channels; i++)
                {
                    float level = data[frame + i];
                    if (level < 0f) level = -level;
                    if (level > peak) peak = level;
                }

                gain += (1f - gain) * recovery;
                if (peak * gain > ceiling) gain = ceiling / peak;
                for (int i = 0; i < channels; i++) data[frame + i] *= gain;
            }
        }
    }
}
