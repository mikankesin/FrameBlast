using System;
using System.Collections.Generic;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Travel
{
    /// <summary>
    /// 写真に収めた目印の記録。シャッターを切ったときに写っていた目印を覚えて、地図から移動できるようにする。
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PhotoCamera))]
    public class TravelLog : MonoBehaviour
    {
        [Tooltip("目印の絵を写す部品")]
        [SerializeField] PhotoImageRecorder imageRecorder;

        readonly List<TravelRecord> records = new List<TravelRecord>();

        /// <summary>初めて目印を撮ったとき</summary>
        public event Action<TravelPoint> Found;

        /// <summary>地図を開いたとき</summary>
        public event Action MapOpened;

        public IReadOnlyList<TravelRecord> Records => records;

        void OnEnable() => PhotoCamera.ShutterOpened += OnShutterOpened;

        void OnDisable() => PhotoCamera.ShutterOpened -= OnShutterOpened;

        void OnDestroy()
        {
            foreach (TravelRecord record in records) record.Picture?.Release();
        }

        /// <summary>point の記録。まだ撮っていなければ null</summary>
        public TravelRecord Find(TravelPoint point) => records.Find(r => r.PointId == point.Id);

        /// <summary>地図から point に移動できるか</summary>
        public bool CanTravel(TravelPoint point) => Find(point) != null;

        /// <summary>地図を開いたことを知らせる（案内に使う）</summary>
        public void NotifyMapOpened() => MapOpened?.Invoke();

        void OnShutterOpened(PhotoCamera photoCamera)
        {
            foreach (TravelPoint point in TravelPoint.Active)
            {
                if (Find(point) != null || !point.IsInFrame(photoCamera.ViewCamera, photoCamera.Framing.occlusionMask)) continue;
                records.Add(new TravelRecord(point.Id, new PhotoPicture(imageRecorder.Record(photoCamera.ViewCamera))));
                Found?.Invoke(point);
            }
        }

        /// <summary>セーブしてあった記録に戻す</summary>
        public void Restore(IEnumerable<TravelRecord> saved)
        {
            records.Clear();
            records.AddRange(saved);
        }
    }
}
