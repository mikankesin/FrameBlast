using FrameBlast.Abilities;
using FrameBlast.Audio;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Photography
{
    /// <summary>カメラと写真の音（構える・シャッター・手札を選ぶ・印・撃つ）</summary>
    [RequireComponent(typeof(PlayerAim), typeof(PhotoCamera), typeof(PhotoLauncher))]
    [RequireComponent(typeof(PhotoFocus), typeof(PhotoModes))]
    public class PhotoSounds : MonoBehaviour
    {
        [Header("カメラ")]
        [SerializeField] SoundData raise;
        [SerializeField] SoundData lower;
        [SerializeField] SoundData shutter;
        [Tooltip("写真が撮れた（シャッターの音に重ねる）")]
        [SerializeField] SoundData photoTaken;
        [Tooltip("何も写っていなかった（シャッターの音の代わりに鳴らす）")]
        [SerializeField] SoundData shutterMissed;
        [Tooltip("ピントの合う相手が替わった・写りがとても良くなった")]
        [SerializeField] SoundData focus;
        [Tooltip("技の写真を撮れる、攻撃の瞬間になった")]
        [SerializeField] SoundData techniqueReady;
        [Tooltip("写真のモードを切り替えた")]
        [SerializeField] SoundData switchMode;

        [Header("手札")]
        [SerializeField] PhotoAlbum album;
        [SerializeField] SoundData select;
        [Tooltip("まとめて撃つ印を付けた")]
        [SerializeField] SoundData mark;
        [Tooltip("まとめて撃つ印を外した")]
        [SerializeField] SoundData unmark;

        [Header("撃つ")]
        [SerializeField] SoundData fire;
        [Tooltip("2 枚以上をまとめて撃った")]
        [SerializeField] SoundData fireVolley;
        [Tooltip("撃てる写真がない・狙う相手がいない")]
        [SerializeField] SoundData cannotFire;

        PlayerAim aim;
        PhotoCamera photoCamera;
        PhotoLauncher launcher;
        PhotoFocus photoFocus;
        PhotoModes modes;
        bool wasAiming;
        int photoCount;
        int markCount;

        void Awake()
        {
            aim = GetComponent<PlayerAim>();
            photoCamera = GetComponent<PhotoCamera>();
            launcher = GetComponent<PhotoLauncher>();
            photoFocus = GetComponent<PhotoFocus>();
            modes = GetComponent<PhotoModes>();
        }

        void OnEnable()
        {
            photoCamera.ShutterReleased += OnShutterReleased;
            photoFocus.SubjectChanged += OnFocused;
            photoFocus.ReachedHigh += OnFocused;
            photoFocus.TechniqueReady += OnTechniqueReady;
            modes.Switched += OnModeSwitched;
            album.SelectionChanged += OnSelectionChanged;
            album.MarksChanged += OnMarksChanged;
            launcher.Fired += OnFired;
            launcher.FireFailed += OnFireFailed;
        }

        void OnDisable()
        {
            photoCamera.ShutterReleased -= OnShutterReleased;
            photoFocus.SubjectChanged -= OnFocused;
            photoFocus.ReachedHigh -= OnFocused;
            photoFocus.TechniqueReady -= OnTechniqueReady;
            modes.Switched -= OnModeSwitched;
            album.SelectionChanged -= OnSelectionChanged;
            album.MarksChanged -= OnMarksChanged;
            launcher.Fired -= OnFired;
            launcher.FireFailed -= OnFireFailed;
        }

        void Update()
        {
            if (aim.IsAiming == wasAiming) return;
            wasAiming = aim.IsAiming;
            SoundPlayer.Play(wasAiming ? raise : lower);
        }

        void OnShutterReleased(ShutterResult result)
        {
            SoundPlayer.Play(result == ShutterResult.Missed ? shutterMissed : shutter);
            if (result == ShutterResult.Photo) SoundPlayer.Play(photoTaken);
        }

        /// <summary>続けて替わったときに鳴りすぎないようにする間隔は、音のデータ（minInterval）で決める</summary>
        void OnFocused() => SoundPlayer.Play(focus);

        void OnTechniqueReady() => SoundPlayer.Play(techniqueReady);

        void OnModeSwitched() => SoundPlayer.Play(switchMode);

        /// <summary>写真が増えたり減ったりして、選ぶ写真が替わったときは鳴らさない（撮った音・撃った音が鳴る）</summary>
        void OnSelectionChanged(Photo photo)
        {
            bool browsed = photo != null && album.Photos.Count == photoCount;
            photoCount = album.Photos.Count;
            if (browsed) SoundPlayer.Play(select);
        }

        void OnMarksChanged()
        {
            int count = album.Marked.Count;
            bool added = count > markCount;
            markCount = count;
            if (album.Photos.Count == photoCount) SoundPlayer.Play(added ? mark : unmark);
        }

        void OnFired(int count) => SoundPlayer.Play(count > 1 ? fireVolley : fire);

        void OnFireFailed() => SoundPlayer.Play(cannotFire);
    }
}
