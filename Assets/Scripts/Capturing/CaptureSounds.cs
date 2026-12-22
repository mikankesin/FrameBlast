using FrameBlast.Audio;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Capturing
{
    /// <summary>使い捨てカメラの音（持ち替え・捕まえられるようになった・捕まえた・捕まえられなかった）</summary>
    [RequireComponent(typeof(CaptureCamera))]
    public class CaptureSounds : MonoBehaviour
    {
        [SerializeField] SoundData switchCamera;
        [Tooltip("狙っている相手が、捕まえられるようになった")]
        [SerializeField] SoundData ready;
        [SerializeField] SoundData captured;
        [Tooltip("捕まえられなかった・持っていない")]
        [SerializeField] SoundData failed;

        CaptureCamera captureCamera;
        bool wasReady;

        void Awake()
        {
            captureCamera = GetComponent<CaptureCamera>();
        }

        void OnEnable()
        {
            captureCamera.Switched += OnSwitched;
            captureCamera.Captured += OnCaptured;
            captureCamera.Escaped += OnFailed;
            captureCamera.Refused += OnFailed;
        }

        void OnDisable()
        {
            captureCamera.Switched -= OnSwitched;
            captureCamera.Captured -= OnCaptured;
            captureCamera.Escaped -= OnFailed;
            captureCamera.Refused -= OnFailed;
        }

        void Update()
        {
            bool isReady = captureCamera.IsActive && captureCamera.State == CaptureState.Ready;
            if (isReady && !wasReady) SoundPlayer.Play(ready);
            wasReady = isReady;
        }

        void OnSwitched(bool active) => SoundPlayer.Play(switchCamera);
        void OnCaptured(Photo photo) => SoundPlayer.Play(captured);
        void OnFailed() => SoundPlayer.Play(failed);
    }
}
