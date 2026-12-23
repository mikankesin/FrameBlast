using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Capturing
{
    /// <summary>使い捨てカメラで撮ったときの演出を出す（捕まえた・捕まえられなかった）</summary>
    [RequireComponent(typeof(CaptureCamera), typeof(PhotoCamera))]
    public class CaptureEffects : MonoBehaviour
    {
        [SerializeField] CapturedPhotoEffect capturedEffect;
        [SerializeField] EscapedFrameEffect escapedEffect;
        [Tooltip("写真が飛んでくる場所（足元からのずれ）。一人称のときに、画面の下へ消える高さにする")]
        [SerializeField] Vector3 handOffset = new Vector3(0f, 0.95f, 0.15f);

        CaptureCamera captureCamera;
        PhotoCamera photoCamera;

        void Awake()
        {
            captureCamera = GetComponent<CaptureCamera>();
            photoCamera = GetComponent<PhotoCamera>();
        }

        void OnEnable()
        {
            captureCamera.Captured += OnCaptured;
            captureCamera.Escaped += OnEscaped;
        }

        void OnDisable()
        {
            captureCamera.Captured -= OnCaptured;
            captureCamera.Escaped -= OnEscaped;
        }

        // どちらも、呼ばれたときの Target が撮った相手

        void OnCaptured(Photo photo)
        {
            CapturedPhotoEffect effect = Instantiate(capturedEffect);
            effect.Play(photoCamera.ViewCamera, captureCamera.Target.BodyBounds, photo, transform, handOffset);
        }

        void OnEscaped()
        {
            EscapedFrameEffect effect = Instantiate(escapedEffect);
            effect.Play(photoCamera.ViewCamera, captureCamera.Target.BodyBounds, captureCamera.Target.transform);
        }
    }
}
