using System;
using System.Collections.Generic;
using FrameBlast.Equipment;
using FrameBlast.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FrameBlast.Photography
{
    /// <summary>
    /// シャッター。構えている間に Shutter を押すと、画面に写っている被写体を調べて写真にする。
    /// ・写っている被写体のうち、いちばん狙えているもの（SubjectFraming.AimOffset）を主役にする
    /// ・モンスターなら、部位と撮った角度も記録する
    /// ・写真は PhotoAlbum に入れる。何も写っていなければ写真にならない
    /// </summary>
    [RequireComponent(typeof(PlayerAim))]
    public class PhotoCamera : MonoBehaviour
    {
        [Header("入力")]
        [Tooltip("InputSystem_Actions の Player/Shutter")]
        [SerializeField] InputActionReference shutterAction;

        [Header("撮影")]
        [Tooltip("写す画面のカメラ（Cinemachine Brain が付いている Main Camera）。空なら Camera.main")]
        [SerializeField] Camera viewCamera;
        [Tooltip("撮った写真を入れる場所")]
        [SerializeField] PhotoAlbum album;
        [Tooltip("写真の絵を作る部品。空なら、絵のない写真になる")]
        [SerializeField] PhotoImageRecorder imageRecorder;
        [Tooltip("次に撮れるまでの時間（秒）。部品の強化（PlayerStat.ShutterInterval）で短くなる")]
        [SerializeField, Min(0f)] float shutterCooldown = 1.5f;
        [Tooltip("構えてから撮れるようになるまでの時間（秒）。カメラの切り替えが終わる前に撮らないようにする")]
        [SerializeField, Min(0f)] float readyDelay = 0.2f;
        [SerializeField] FramingSettings framing = new FramingSettings();

        [Header("開発用")]
        [Tooltip("撮った写真の中身をコンソールに出す")]
        [SerializeField] bool logShots = true;

        readonly List<SubjectFraming> visible = new List<SubjectFraming>();
        PlayerAim aim;
        PlayerStats stats;
        float lastShotTime = float.NegativeInfinity;
        float aimStartTime;
        bool wasAiming;

        /// <summary>シャッターを切ったとき（写真になったかどうかにかかわらず）。演出・音に使う</summary>
        public event Action ShutterReleased;
        /// <summary>写真が撮れたとき</summary>
        public event Action<Photo> PhotoTaken;

        public FramingSettings Framing => framing;

        /// <summary>次に撮れるまでの進み具合（0〜1）。1 なら撮れる</summary>
        public float ShutterCharge
        {
            get
            {
                float interval = ShutterInterval;
                return interval <= 0f ? 1f : Mathf.Clamp01((Time.time - lastShotTime) / interval);
            }
        }

        /// <summary>装備を合わせた、次に撮れるまでの時間（秒）</summary>
        float ShutterInterval => shutterCooldown * StatMultiplier(PlayerStat.ShutterInterval);

        /// <summary>写す画面のカメラ</summary>
        public Camera ViewCamera => viewCamera != null ? viewCamera : Camera.main;

        void Awake()
        {
            aim = GetComponent<PlayerAim>();
            stats = GetComponent<PlayerStats>();
        }

        void OnEnable()
        {
            if (shutterAction != null) shutterAction.action.Enable();
        }

        void Update()
        {
            if (aim.IsAiming && !wasAiming) aimStartTime = Time.time;
            wasAiming = aim.IsAiming;

            if (shutterAction == null || !shutterAction.action.WasPressedThisFrame()) return;
            if (!CanShoot()) return;

            lastShotTime = Time.time;
            ShutterReleased?.Invoke();

            Photo photo = Capture();
            if (photo == null)
            {
                if (logShots) Debug.Log("[Photo] 何も写っていません");
                return;
            }

            if (album != null)
            {
                if (imageRecorder != null) photo.AttachImage(imageRecorder.Record(ViewCamera));
                album.Add(photo);
            }
            PhotoTaken?.Invoke(photo);
            if (logShots) Debug.Log(Describe(photo));
        }

        bool CanShoot()
        {
            return aim.IsAiming
                && Time.time - aimStartTime >= readyDelay
                && ShutterCharge >= 1f;
        }

        /// <summary>装備による倍率</summary>
        float StatMultiplier(PlayerStat stat) => stats != null ? stats.Current.Multiplier(stat) : 1f;

        /// <summary>今の画面を写真にする。何も写っていなければ null</summary>
        public Photo Capture()
        {
            Camera cam = ViewCamera;
            if (cam == null) return null;

            visible.Clear();
            foreach (PhotoSubject subject in PhotoSubject.Active)
            {
                if (PhotoAnalyzer.TryMeasure(cam, subject, framing, out SubjectFraming measured)) visible.Add(measured);
            }
            if (visible.Count == 0) return null;

            SubjectFraming main = visible[0];
            for (int i = 1; i < visible.Count; i++)
            {
                if (visible[i].AimOffset < main.AimOffset) main = visible[i];
            }

            PhotoSubject target = main.Subject;
            Vector3 cameraPosition = cam.transform.position;
            BodyPart part = BodyPart.None;
            ShotDirection direction = ShotDirection.Front;
            ShotElevation elevation = ShotElevation.Level;

            if (target.Data.Kind == SubjectKind.Monster)
            {
                part = PhotoAnalyzer.FindCenteredPart(cam, target);
                direction = PhotoAnalyzer.GetDirection(target.transform, cameraPosition);
                target.TryGetWorldBounds(out Bounds bounds);
                elevation = PhotoAnalyzer.GetElevation(bounds.center, cameraPosition, framing);
            }

            float quality = Mathf.Clamp01(main.Quality * StatMultiplier(PlayerStat.PhotoQuality));
            return new Photo(target.Data, quality, part, direction, elevation, Time.time);
        }

        static string Describe(Photo photo)
        {
            string text = $"[Photo] {photo.Subject.DisplayName}（{photo.Kind}／属性 {photo.Element}）写り {photo.Quality:P0}";
            if (photo.Kind == SubjectKind.Monster)
                text += $"／部位 {photo.Part}／方向 {photo.Direction}／高さ {photo.Elevation}";
            return text;
        }
    }
}
