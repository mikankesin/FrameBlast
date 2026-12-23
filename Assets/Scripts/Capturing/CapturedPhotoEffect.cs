using System.Collections;
using DG.Tweening;
using FrameBlast.Combat;
using FrameBlast.Effects;
using FrameBlast.Enemies;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Capturing
{
    /// <summary>
    /// 捕まえた瞬間の演出。光の枠が相手を囲む → 相手が枠に吸い込まれる → 本物の写真になる → プレイヤーの手元に飛んでくる。
    /// 吸い込まれる動きは EnemyBrain がするので、時間をそれに合わせる。
    /// </summary>
    [RequireComponent(typeof(CaptureFrame))]
    public class CapturedPhotoEffect : MonoBehaviour
    {
        const float PullStart = EnemyBrain.CaptureHoldTime;
        const float PullEnd = PullStart + EnemyBrain.ShrinkTime;
        /// <summary>届いたあと、きらめきが消えるのを待つ時間（秒）</summary>
        const float FadeTime = 0.8f;
        /// <summary>飛んでくる途中で持ち上がる高さ（m）</summary>
        const float FlyArc = 0.35f;
        /// <summary>飛んでいる時間のうち、きらめきを残す割合</summary>
        const float TrailShare = 0.7f;

        [Header("時間（秒）")]
        [Tooltip("枠が相手を囲むまで")]
        [SerializeField, Min(0.01f)] float snapTime = 0.18f;
        [Tooltip("写真になってから、手元に飛び始めるまで")]
        [SerializeField, Min(0f)] float showTime = 0.3f;
        [Tooltip("手元に飛んでくるまで")]
        [SerializeField, Min(0.01f)] float flyTime = 0.32f;

        [Header("見た目")]
        [SerializeField] Color lineColor = new Color(1f, 0.8f, 0.35f);
        [Tooltip("写真になったときの大きさ（囲んだときを 1 とする）")]
        [SerializeField, Min(0.1f)] float printScale = 1.25f;
        [Tooltip("手元に届いたときの大きさ（囲んだときを 1 とする）")]
        [SerializeField, Range(0.01f, 1f)] float arrivalScale = 0.12f;
        [Tooltip("飛んでいる間に残すきらめき")]
        [SerializeField] ParticleSystem trail;

        [Header("エフェクト")]
        [Tooltip("相手が吸い込まれている間。写真の属性の色に染める")]
        [SerializeField] OneShotEffect pullEffect;
        [Tooltip("写真になった瞬間。写真の属性の色に染める")]
        [SerializeField] OneShotEffect printEffect;

        CaptureFrame frame;
        Transform receiver;
        Vector3 receiverOffset;
        Vector3 flyStart;
        float shownScale;

        void Awake()
        {
            frame = GetComponent<CaptureFrame>();
        }

        /// <summary>始める。終わると自分で消える</summary>
        /// <param name="receiver">写真を受け取る人</param>
        /// <param name="receiverOffset">受け取る人の、足元から手元までのずれ</param>
        public void Play(Camera view, Bounds subject, Photo photo, Transform receiver, Vector3 receiverOffset)
        {
            this.receiver = receiver;
            this.receiverOffset = receiverOffset;
            frame.Surround(view, subject);
            frame.SetPicture(photo.Image);
            shownScale = frame.LimitScale(printScale);
            frame.Hide();
            StartCoroutine(Run(subject, ElementColors.For(photo.Element)));
        }

        IEnumerator Run(Bounds subject, Color element)
        {
            // 写真の絵は、このフレームの終わりに写る。枠が写り込まないように、それまでは何も見せない
            yield return new WaitForEndOfFrame();

            float subjectSize = Mathf.Max(subject.size.x, subject.size.y, subject.size.z);
            Sequence sequence = DOTween.Sequence().SetLink(gameObject);
            // 囲む
            sequence.Insert(0f, Animate(snapTime, Ease.OutBack, t => frame.SetScale(Mathf.LerpUnclamped(1.7f, 1f, t))));
            sequence.Insert(0f, Animate(snapTime, Ease.OutQuad, t => frame.SetLine(WithAlpha(lineColor, t))));
            // 吸い込む
            sequence.InsertCallback(PullStart, () => EffectPlayer.PlayAt(pullEffect, subject.center, Quaternion.identity, subjectSize, element));
            sequence.Insert(PullStart, Animate(PullEnd - PullStart, Ease.InQuad, t =>
            {
                frame.SetScale(Mathf.Lerp(1f, 0.92f, t));
                frame.SetFlashAlpha(t * t);
            }));
            // 写真になる
            sequence.InsertCallback(PullEnd, () =>
            {
                frame.SetPhotoAlpha(1f);
                EffectPlayer.PlayAt(printEffect, transform.position, transform.rotation, frame.Height, element);
            });
            sequence.Insert(PullEnd, Animate(0.22f, Ease.OutBack, t =>
            {
                frame.SetScale(Mathf.LerpUnclamped(0.92f, shownScale, t));
                frame.Roll = Mathf.LerpUnclamped(0f, -5f, t);
            }));
            sequence.Insert(PullEnd, Animate(showTime, Ease.OutQuad, t => frame.SetFlashAlpha(1f - t)));
            // 手元に飛んでくる
            float flyAt = PullEnd + showTime;
            sequence.InsertCallback(flyAt, StartFlying);
            sequence.Insert(flyAt, Animate(flyTime, Ease.InQuad, Fly));
            // カメラのすぐ前に、大きなきらめきを残さない
            sequence.InsertCallback(flyAt + flyTime * TrailShare, () => trail.Stop());
            sequence.InsertCallback(flyAt + flyTime, frame.Hide);
            sequence.AppendInterval(FadeTime);
            sequence.OnComplete(() => Destroy(gameObject));
        }

        void StartFlying()
        {
            flyStart = transform.position;
            trail.Play();
        }

        void Fly(float t)
        {
            Vector3 end = receiver.TransformPoint(receiverOffset);
            transform.position = Vector3.Lerp(flyStart, end, t) + Vector3.up * (Mathf.Sin(t * Mathf.PI) * FlyArc);
            frame.SetScale(Mathf.Lerp(shownScale, arrivalScale, t));
            frame.Roll = Mathf.Lerp(-5f, -30f, t);
        }

        static Tween Animate(float duration, Ease ease, DG.Tweening.Core.DOSetter<float> apply)
        {
            return DOTween.To(apply, 0f, 1f, duration).SetEase(ease);
        }

        static Color WithAlpha(Color color, float alpha) => new Color(color.r, color.g, color.b, alpha);
    }
}
