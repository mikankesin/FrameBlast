using System.Collections;
using DG.Tweening;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Photography
{
    /// <summary>
    /// 写真が撮れた瞬間の手ごたえ。視野をほんの少し寄せて戻し、ごく短い間だけ時間をほぼ止める。
    /// どちらも 0 にすると、その演出だけなくせる（画面が動くと酔う人のため）。
    /// </summary>
    [RequireComponent(typeof(PhotoCamera), typeof(PlayerAim))]
    public class ShutterImpact : MonoBehaviour
    {
        [Header("視野")]
        [Tooltip("視野を寄せる角度（度）。0 で寄せない")]
        [SerializeField, Range(0f, 5f)] float zoomAngle = 1.5f;
        [SerializeField, Min(0.01f)] float zoomInTime = 0.04f;
        [SerializeField, Min(0.01f)] float zoomOutTime = 0.1f;

        [Header("ヒットストップ")]
        [Tooltip("止めている時間（実時間の秒）。長いとテンポが崩れる。0 で止めない")]
        [SerializeField, Range(0f, 0.05f)] float stopTime = 0.045f;
        [Tooltip("止めている間の、時間の速さ")]
        [SerializeField, Range(0.01f, 1f)] float stopScale = 0.05f;

        PhotoCamera photoCamera;
        PlayerAim aim;
        Tween zoom;
        bool stopping;
        float stopEndTime;

        void Awake()
        {
            photoCamera = GetComponent<PhotoCamera>();
            aim = GetComponent<PlayerAim>();
        }

        void OnEnable()
        {
            photoCamera.PhotoTaken += OnPhotoTaken;
        }

        void OnDisable()
        {
            photoCamera.PhotoTaken -= OnPhotoTaken;
            StopAllCoroutines();
            zoom?.Kill();
            aim.FieldOfViewOffset = 0f;
            if (stopping && Time.timeScale == stopScale) Time.timeScale = 1f;
            stopping = false;
        }

        void OnPhotoTaken(Photo photo)
        {
            StartCoroutine(Zoom());
            Stop();
        }

        IEnumerator Zoom()
        {
            // 撮ったフレームの画面がそのまま写真になるので、次のフレームから動かす
            yield return null;
            zoom?.Kill();
            if (zoomAngle <= 0f) yield break;
            zoom = DOTween.Sequence()
                .Append(DOTween.To(() => aim.FieldOfViewOffset, value => aim.FieldOfViewOffset = value, -zoomAngle, zoomInTime).SetEase(Ease.OutQuad))
                .Append(DOTween.To(() => aim.FieldOfViewOffset, value => aim.FieldOfViewOffset = value, 0f, zoomOutTime).SetEase(Ease.InOutQuad))
                .SetUpdate(true)
                .SetLink(gameObject);
        }

        void Stop()
        {
            // メニューなどが時間を変えているときは、手を出さない
            if (stopTime <= 0f || Time.timeScale != 1f) return;
            Time.timeScale = stopScale;
            stopEndTime = Time.unscaledTime + stopTime;
            stopping = true;
        }

        void Update()
        {
            if (!stopping || Time.unscaledTime < stopEndTime) return;
            // 止めている間にメニューが開いたら、閉じるまで待つ。メニューは閉じるときに stopScale へ戻すので、そのあとで直す
            if (Time.timeScale == 0f) return;
            Time.timeScale = 1f;
            stopping = false;
        }
    }
}
