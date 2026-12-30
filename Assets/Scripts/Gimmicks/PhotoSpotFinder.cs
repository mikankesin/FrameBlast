using System.Collections.Generic;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Gimmicks
{
    /// <summary>
    /// 持っている写真が使える場所を、文字を使わずに教える。プレイヤーに付ける。
    /// ・撮った写真が近くの仕掛けで使えるなら、的に輪が出て、手札のカードと同じ拍子で動く
    /// ・そのあとも、その写真を選んでいる間は、輪が弱く出続ける
    /// ・仕掛けを狙うと、手札の中の合う写真が分かる（PhotoHandView が持ち上げる）
    /// </summary>
    [RequireComponent(typeof(PhotoCamera), typeof(PhotoLauncher))]
    public class PhotoSpotFinder : MonoBehaviour
    {
        [Tooltip("この距離までの仕掛けを教える（m）")]
        [SerializeField, Min(1f)] float range = 45f;
        [Tooltip("撮ってから、強く知らせる時間（秒）。写真が手札に入るまでの時間も含む")]
        [SerializeField, Min(0f)] float callTime = 5.5f;
        [Tooltip("探し直す間隔（秒）")]
        [SerializeField, Min(0.02f)] float interval = 0.15f;
        [Tooltip("的に出す輪")]
        [SerializeField] PhotoSpotMark markPrefab;
        [Tooltip("同時に出す輪の数")]
        [SerializeField, Min(1)] int markLimit = 4;

        readonly List<IPhotoSpot> found = new List<IPhotoSpot>();
        readonly List<PhotoSpotMark> marks = new List<PhotoSpotMark>();
        PhotoCamera photoCamera;
        PhotoLauncher launcher;
        Photo called;
        IPhotoSpot aimed;
        float callEnd;
        float nextCheck;

        void Awake()
        {
            photoCamera = GetComponent<PhotoCamera>();
            launcher = GetComponent<PhotoLauncher>();
        }

        void OnEnable() => photoCamera.PhotoTaken += OnPhotoTaken;

        void OnDisable()
        {
            photoCamera.PhotoTaken -= OnPhotoTaken;
            foreach (PhotoSpotMark mark in marks) if (mark != null) mark.Hide();
        }

        /// <summary>撮ったばかりで、近くに使える場所がある写真か</summary>
        public bool IsCalling(Photo photo) => photo != null && photo == called && Time.time < callEnd;

        /// <summary>今狙っている仕掛けに合う写真か</summary>
        public bool FitsAim(Photo photo) => aimed != null && aimed.Wants(photo);

        void OnPhotoTaken(Photo photo)
        {
            Find(photo);
            if (found.Count == 0) return;
            called = photo;
            callEnd = Time.time + callTime;
            nextCheck = 0f;
        }

        void Update()
        {
            if (Time.time < nextCheck) return;
            nextCheck = Time.time + interval;

            // 撃ってしまった写真のことは、もう知らせない
            if (called != null && (Time.time >= callEnd || !Holds(called))) called = null;
            Photo photo = called ?? launcher.Album.Selected;
            Find(photo);
            for (int i = 0; i < Mathf.Max(found.Count, marks.Count); i++)
            {
                if (i >= marks.Count) marks.Add(Instantiate(markPrefab));
                if (i < found.Count) marks[i].Show(found[i], transform, called != null);
                else marks[i].Hide();
            }
            aimed = FindAimed();
        }

        bool Holds(Photo photo)
        {
            foreach (Photo held in launcher.Album.Photos) if (held == photo) return true;
            // 手札に入るのは、撮ったあと
            return Time.time < callEnd - callTime + 0.5f;
        }

        /// <summary>photo を使える、近くの場所を found に入れる。近い順</summary>
        void Find(Photo photo)
        {
            found.Clear();
            if (photo == null) return;
            foreach (IPhotoSpot spot in PhotoSpots.All)
                if (DistanceTo(spot) <= range && spot.Wants(photo)) found.Add(spot);
            found.Sort((a, b) => DistanceTo(a).CompareTo(DistanceTo(b)));
            if (found.Count > markLimit) found.RemoveRange(markLimit, found.Count - markLimit);
        }

        float DistanceTo(IPhotoSpot spot) => Vector3.Distance(spot.MarkPoint(transform), transform.position);

        IPhotoSpot FindAimed()
        {
            if (launcher.Album.Photos.Count == 0 || !(launcher.FindTarget() is GimmickTarget target)) return null;
            return target;
        }
    }
}
