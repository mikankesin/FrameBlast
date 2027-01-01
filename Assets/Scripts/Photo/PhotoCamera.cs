using System;
using System.Collections.Generic;
using FrameBlast.Abilities;
using FrameBlast.Equipment;
using FrameBlast.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FrameBlast.Photography
{
    /// <summary>
    /// シャッター。構えている間に Shutter を押すと、画面に写っている被写体を調べて写真にする。
    /// ・写っている被写体のうち、いちばん狙えているもの（SubjectFraming.AimOffset）を主役にする。
    /// 　技の写真になるモンスターが画面の中央に重なっていれば、手前の弾よりも、そのモンスターを主役にする
    /// ・モンスターなら、部位と撮った角度も記録する。手札の印の写真とコンボになる角度・部位には、寄せて決める（ComboAim）
    /// ・今のモード（PhotoModes）を写真に記録し、写っていたもの全部に、写ったことを知らせる
    /// ・モンスターが攻撃している瞬間なら、技の写真になる（IPhotoTechnique）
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
        readonly List<PhotoSubject> exposed = new List<PhotoSubject>();
        PlayerAim aim;
        PhotoModes modes;
        PlayerStats stats;
        IShutterCatch shutterCatch;
        IPhotoTechnique technique;
        IPhotoPassive passive;
        float lastShotTime = float.NegativeInfinity;
        float aimStartTime;
        bool wasAiming;

        /// <summary>今シーンで使っているカメラ。なければ null</summary>
        public static PhotoCamera Current { get; private set; }
        /// <summary>シャッターを切ったとき。何も写っていなくても呼ぶ（構図を見る仕掛けに使う）</summary>
        public static event Action<PhotoCamera> ShutterOpened;

        /// <summary>シャッターを切ったとき（写真になったかどうかにかかわらず）。演出・音に使う</summary>
        public event Action<ShutterResult> ShutterReleased;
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
        float ShutterInterval => shutterCooldown * StatMultiplier(PlayerStat.ShutterInterval) * (passive != null ? passive.ShutterScale : 1f);

        /// <summary>構え終わって、撮れる状態か（次に撮れるまでの待ち時間は含まない）</summary>
        public bool IsReady => aim.IsAiming && wasAiming && Time.time - aimStartTime >= readyDelay;

        /// <summary>写す画面のカメラ</summary>
        public Camera ViewCamera => viewCamera != null ? viewCamera : Camera.main;

        void Awake()
        {
            aim = GetComponent<PlayerAim>();
            stats = GetComponent<PlayerStats>();
            modes = GetComponent<PhotoModes>();
            shutterCatch = GetComponent<IShutterCatch>();
            technique = GetComponent<IPhotoTechnique>();
            passive = GetComponent<IPhotoPassive>();
        }

        void OnEnable()
        {
            Current = this;
            if (shutterAction != null) shutterAction.action.Enable();
        }

        void OnDisable()
        {
            if (Current == this) Current = null;
        }

        void Update()
        {
            if (aim.IsAiming && !wasAiming) aimStartTime = Time.time;
            wasAiming = aim.IsAiming;

            if (shutterAction == null || !shutterAction.action.WasPressedThisFrame()) return;
            if (!CanShoot()) return;

            lastShotTime = Time.time;
            bool taken = TryPreview(out PhotoPreview preview);
            // このあと探し直しても変わらないように、写っていたものを控えておく
            exposed.Clear();
            foreach (SubjectFraming framed in visible) exposed.Add(framed.Subject);
            bool caught = shutterCatch != null && shutterCatch.HasCatch;
            ShutterReleased?.Invoke(taken ? ShutterResult.Photo : caught ? ShutterResult.ItemsOnly : ShutterResult.Missed);
            ShutterOpened?.Invoke(this);
            if (!taken)
            {
                if (logShots) Debug.Log("[Photo] 何も写っていません");
                return;
            }

            Photo photo = Take(preview);
            passive?.OnTaken(photo, preview.Subject, exposed);
            if (album != null) album.Add(photo);
            PhotoTaken?.Invoke(photo);
            preview.Subject.NotifyTaken(photo);
            foreach (PhotoSubject subject in exposed) if (subject != null) subject.NotifyExposed(photo);
            if (logShots) Debug.Log(Describe(photo));
        }

        bool CanShoot()
        {
            return IsReady && ShutterCharge >= 1f;
        }

        /// <summary>今のモードの能力。「ふつう」なら null</summary>
        CameraAbilityData Mode => modes != null ? modes.Mode : null;

        /// <summary>装備による倍率</summary>
        float StatMultiplier(PlayerStat stat) => stats != null ? stats.Current.Multiplier(stat) : 1f;

        /// <summary>今の画面の主役を探す。何も写っていなければ false</summary>
        bool TryFindMain(out SubjectFraming main)
        {
            main = default;
            Camera cam = ViewCamera;
            if (cam == null) return false;

            visible.Clear();
            foreach (PhotoSubject subject in PhotoSubject.Active)
            {
                if (PhotoAnalyzer.TryMeasure(cam, subject, framing, out SubjectFraming measured)) visible.Add(measured);
            }
            if (visible.Count == 0) return false;

            main = visible[0];
            for (int i = 1; i < visible.Count; i++)
            {
                if (visible[i].AimOffset < main.AimOffset) main = visible[i];
            }
            if (main.Subject.Data.Kind == SubjectKind.Attack && TryFindAttacker(out SubjectFraming attacker)) main = attacker;
            return true;
        }

        /// <summary>画面の中央に重なっていて、今撮れば技の写真になるモンスターを探す。撃った瞬間の弾に、主役を取られないようにする</summary>
        bool TryFindAttacker(out SubjectFraming attacker)
        {
            attacker = default;
            if (technique == null) return false;
            bool found = false;
            foreach (SubjectFraming framed in visible)
            {
                if (framed.Subject.Data.Kind != SubjectKind.Monster || !framed.ScreenRect.Contains(PhotoAnalyzer.ScreenCenter)) continue;
                if (found && framed.AimOffset >= attacker.AimOffset) continue;
                if (!technique.CanCapture(framed.Subject, Mode)) continue;
                attacker = framed;
                found = true;
            }
            return found;
        }

        /// <summary>最後に調べたとき（TryPreview）に、画面に写っていたもの</summary>
        public IReadOnlyList<SubjectFraming> Visible => visible;

        /// <summary>今撮ったら、どんな写真になるかを調べる。何も写らなければ false</summary>
        public bool TryPreview(out PhotoPreview preview)
        {
            bool found = TryFindMain(out SubjectFraming main);
            preview = found ? Examine(main) : default;
            return found;
        }

        /// <summary>main を主役にした写真の中身（部位・角度・写りの良さ）を決める</summary>
        PhotoPreview Examine(SubjectFraming main)
        {
            Camera cam = ViewCamera;
            PhotoSubject target = main.Subject;
            Vector3 cameraPosition = cam.transform.position;
            BodyPart part = BodyPart.None;
            ShotDirection direction = ShotDirection.Front;
            ShotElevation elevation = ShotElevation.Level;

            if (target.Data.Kind == SubjectKind.Monster)
            {
                ComboAim combo = album != null ? ComboAim.For(album.Marked) : default;
                part = PhotoAnalyzer.FindCenteredPart(cam, target, main.ScreenRect, combo);
                direction = PhotoAnalyzer.GetDirection(target.transform, cameraPosition, combo);
                target.TryGetWorldBounds(out Bounds bounds);
                elevation = PhotoAnalyzer.GetElevation(bounds.center, cameraPosition, framing);
            }

            float quality = Mathf.Clamp01(main.Quality * StatMultiplier(PlayerStat.PhotoQuality) * target.QualityScale(part) * (passive != null ? passive.QualityScale : 1f));
            bool isTechnique = technique != null && technique.CanCapture(target, Mode);
            float distance = Vector3.Distance(cameraPosition, target.transform.position);
            return new PhotoPreview(main, quality, part, direction, elevation, distance, isTechnique);
        }

        /// <summary>preview の中身で、今の画面を写真にする</summary>
        Photo Take(PhotoPreview preview)
        {
            Photo photo = preview.ToPhoto(Time.time, Mode);
            photo.AbilityTimeScale = StatMultiplier(PlayerStat.AbilityTime);
            if (imageRecorder != null) photo.AttachPicture(new PhotoPicture(imageRecorder.Record(ViewCamera)));
            return photo;
        }

        static string Describe(Photo photo)
        {
            string text = $"[Photo] {photo.Subject.DisplayName}（{photo.Kind}／属性 {photo.Element}）写り {photo.Quality:P0}";
            if (photo.Kind == SubjectKind.Monster)
                text += $"／部位 {photo.Part}／方向 {photo.Direction}／高さ {photo.Elevation}";
            if (photo.IsTechnique) text += "／技の写真";
            if (photo.Mode != null) text += $"／モード {photo.Mode.ModeName}";
            if (photo.Motion != PhotoMotion.None) text += $"／動き {photo.Motion}";
            return text;
        }
    }
}
