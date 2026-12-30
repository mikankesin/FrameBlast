using UnityEngine;

namespace FrameBlast.Gimmicks
{
    /// <summary>「この写真は、あそこで使える」を伝える拍子。手札のカードと的の輪が、いつ見ても同じ拍子で動くようにする</summary>
    public static class PhotoBeat
    {
        /// <summary>1 拍の長さ（秒）</summary>
        const float Period = 0.9f;

        /// <summary>今の拍の強さ（0〜1）。拍の頭で 1 になり、すぐに弱まる</summary>
        public static float Strength
        {
            get
            {
                float phase = Mathf.Repeat(Time.time, Period) / Period;
                float rise = Mathf.Clamp01(phase / 0.12f);
                float fall = 1f - Mathf.Clamp01((phase - 0.12f) / 0.6f);
                return rise * fall * fall;
            }
        }

        /// <summary>カードを左右に揺らす量（-1〜1）</summary>
        public static float Shake => Mathf.Sin(Mathf.Repeat(Time.time, Period) * 34f) * Strength;
    }
}
