using System.Collections.Generic;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.CameraSkills
{
    /// <summary>連写。何枚かを、続けてすばやく撮れる。強さは、続けて撮れる枚数。しばらく撮らずにいると、また続けて撮れる</summary>
    public class BurstSkill : CameraSkill
    {
        [Tooltip("続けて撮っている間の、次に撮れるまでの時間の倍率")]
        [SerializeField, Range(0.05f, 1f)] float shutterScale = 0.2f;
        [Tooltip("最後に撮ってから、また続けて撮れるようになるまでの時間（秒）")]
        [SerializeField, Min(0f)] float refillTime = 5f;

        int used;
        float lastTime = float.NegativeInfinity;

        int Left => Time.time - lastTime >= refillTime ? Count : Mathf.Max(0, Count - used);
        int Count => Mathf.RoundToInt(Strength);

        public override float ShutterScale => Left > 0 ? shutterScale : 1f;

        public override string FinderNote(PhotoPreview preview) => Left > 0 ? $"連写　{Left}" : null;

        public override void OnTaken(Photo photo, PhotoSubject subject, IReadOnlyList<PhotoSubject> exposed)
        {
            used = Count - Left + 1;
            lastTime = Time.time;
        }
    }
}
