using System.Collections;
using DG.Tweening;
using FrameBlast.Audio;
using FrameBlast.Photography;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>
    /// シャッターを切ったときの画面の演出。
    /// ・撮れたとき：白く光る → チェキが出る → 弧を描いて手札に飛び込む
    /// ・何も写っていないとき：うっすら暗くなるだけ
    /// 操作は止めない。実時間で動くので、ヒットストップの影響も受けない。HUD の手前の方に置く。
    /// </summary>
    public class ShutterFeedbackView : MonoBehaviour
    {
        [SerializeField] PhotoCamera photoCamera;
        [SerializeField] PhotoAlbum album;
        [SerializeField] PhotoHandView hand;

        [Header("光")]
        [Tooltip("画面いっぱいの画像")]
        [SerializeField] Image flash;
        [SerializeField, Range(0f, 1f)] float flashAlpha = 0.7f;
        [SerializeField, Min(0.01f)] float flashTime = 0.08f;
        [Tooltip("何も写っていないときの暗さ")]
        [SerializeField, Range(0f, 1f)] float missAlpha = 0.28f;
        [SerializeField, Min(0.01f)] float missTime = 0.18f;

        [Header("チェキ")]
        [SerializeField] InstantPhotoView print;
        [Tooltip("出た瞬間の大きさ")]
        [SerializeField, Min(0.1f)] float popScale = 1.08f;
        [Tooltip("落ち着いたときの大きさ")]
        [SerializeField, Min(0.1f)] float restScale = 0.85f;
        [Tooltip("傾きの幅（度）")]
        [SerializeField, Range(0f, 20f)] float tilt = 5f;
        [Tooltip("撮ってから、手札に飛び始めるまでの時間（秒）")]
        [SerializeField, Min(0f)] float flyStart = 0.15f;
        [Tooltip("撮ってから、手札に着くまでの時間（秒）")]
        [SerializeField, Min(0.01f)] float landTime = 0.45f;
        [Tooltip("飛ぶときに持ち上がる高さ（1920×1080 の画面で）")]
        [SerializeField, Min(0f)] float arc = 130f;

        [Header("音")]
        [Tooltip("手札に入った")]
        [SerializeField] SoundData landSound;

        Tween flashTween;
        Sequence flight;
        Coroutine waiting;
        Photo current;
        Vector2 restPosition;

        void Awake()
        {
            restPosition = print.Rect.anchoredPosition;
            print.Hide();
            SetFlash(Color.clear);
        }

        void OnEnable()
        {
            photoCamera.ShutterReleased += OnShutterReleased;
            photoCamera.PhotoTaken += OnPhotoTaken;
            album.PhotoRemoved += OnPhotoRemoved;
        }

        void OnDisable()
        {
            photoCamera.ShutterReleased -= OnShutterReleased;
            photoCamera.PhotoTaken -= OnPhotoTaken;
            album.PhotoRemoved -= OnPhotoRemoved;
            flashTween?.Kill();
            SetFlash(Color.clear);
            Finish();
        }

        void OnShutterReleased(ShutterResult result)
        {
            if (result == ShutterResult.Photo) Flash(Color.white, flashAlpha, flashTime);
            else if (result == ShutterResult.Missed) Flash(Color.black, missAlpha, missTime);
        }

        void OnPhotoTaken(Photo photo)
        {
            // 強化すると、前のチェキが飛んでいる間に次が撮れる。前のものは、すぐ手札に入れる
            Finish();
            current = photo;
            hand.HideCard(photo);
            waiting = StartCoroutine(ShowPrint());
        }

        void OnPhotoRemoved(Photo photo)
        {
            // 写真がなくなると絵も消えるので、チェキも片付ける
            if (photo == current) Finish();
        }

        IEnumerator ShowPrint()
        {
            // 写真の絵は、撮ったフレームを描き終わったときに入る
            yield return null;
            waiting = null;

            RectTransform rect = print.Rect;
            rect.anchoredPosition = restPosition;
            rect.localScale = Vector3.one * popScale;
            rect.localRotation = Quaternion.Euler(0f, 0f, Random.Range(-tilt, tilt));
            print.Show(current);

            Vector3 start = rect.position;
            float roll = Mathf.DeltaAngle(0f, rect.localEulerAngles.z);
            flight = DOTween.Sequence().SetUpdate(true).SetLink(gameObject);
            flight.Insert(0f, rect.DOScale(restScale, flyStart * 0.8f).SetEase(Ease.OutQuad));
            flight.Insert(flyStart, DOTween.To(t => Fly(start, roll, t), 0f, 1f, landTime - flyStart).SetEase(Ease.InOutQuad));
            flight.OnComplete(Land);
        }

        /// <summary>手札のカードへ向かう。構えをやめると手札の大きさが変わるので、着く場所は毎回見直す</summary>
        void Fly(Vector3 start, float roll, float t)
        {
            RectTransform rect = print.Rect;
            Vector3 end = start;
            float endScale = 0f;
            if (hand.TryGetCard(current, out PhotoCardView card))
            {
                RectTransform target = (RectTransform)card.transform;
                end = target.TransformPoint(target.rect.center);
                endScale = target.rect.width * target.lossyScale.x / (rect.rect.width * rect.parent.lossyScale.x);
            }
            rect.position = Vector3.Lerp(start, end, t) + Vector3.up * (Mathf.Sin(t * Mathf.PI) * arc * rect.parent.lossyScale.y);
            rect.localScale = Vector3.one * Mathf.Lerp(restScale, endScale, t);
            rect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(roll, 0f, t));
        }

        void Land()
        {
            Photo landed = current;
            Finish();
            if (hand.TryGetCard(landed, out PhotoCardView card)) card.Punch();
            SoundPlayer.Play(landSound);
        }

        /// <summary>チェキを片付けて、手札のカードを見せる</summary>
        void Finish()
        {
            if (waiting != null) StopCoroutine(waiting);
            waiting = null;
            flight?.Kill();
            flight = null;
            if (current == null) return;
            current = null;
            print.Hide();
            hand.HideCard(null);
        }

        void Flash(Color color, float alpha, float time)
        {
            flashTween?.Kill();
            flashTween = DOTween.To(a => SetFlash(new Color(color.r, color.g, color.b, a)), alpha, 0f, time)
                .SetEase(Ease.OutQuad).SetUpdate(true).SetLink(gameObject);
            SetFlash(new Color(color.r, color.g, color.b, alpha));
        }

        void SetFlash(Color color)
        {
            flash.color = color;
            flash.enabled = color.a > 0f;
        }
    }
}
