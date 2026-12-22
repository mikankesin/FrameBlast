using FrameBlast.Audio;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Photography
{
    /// <summary>カメラと写真の音（構える・シャッター・手札を選ぶ・印・撃つ）</summary>
    [RequireComponent(typeof(PlayerAim), typeof(PhotoCamera), typeof(PhotoLauncher))]
    public class PhotoSounds : MonoBehaviour
    {
        [Header("カメラ")]
        [SerializeField] SoundData raise;
        [SerializeField] SoundData lower;
        [SerializeField] SoundData shutter;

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
        bool wasAiming;
        int photoCount;
        int markCount;

        void Awake()
        {
            aim = GetComponent<PlayerAim>();
            photoCamera = GetComponent<PhotoCamera>();
            launcher = GetComponent<PhotoLauncher>();
        }

        void OnEnable()
        {
            photoCamera.ShutterReleased += OnShutterReleased;
            album.SelectionChanged += OnSelectionChanged;
            album.MarksChanged += OnMarksChanged;
            launcher.Fired += OnFired;
            launcher.FireFailed += OnFireFailed;
        }

        void OnDisable()
        {
            photoCamera.ShutterReleased -= OnShutterReleased;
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

        void OnShutterReleased() => SoundPlayer.Play(shutter);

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
