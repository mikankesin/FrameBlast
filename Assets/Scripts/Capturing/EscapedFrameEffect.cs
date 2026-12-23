using DG.Tweening;
using FrameBlast.Effects;
using UnityEngine;

namespace FrameBlast.Capturing
{
    /// <summary>
    /// 捕まえられなかったときの演出。光の枠が相手を囲むが、はじき返されて割れる。
    /// 相手はそのまま動くので、割れるまで枠がついていく。
    /// </summary>
    [RequireComponent(typeof(CaptureFrame))]
    public class EscapedFrameEffect : MonoBehaviour
    {
        [Header("時間（秒）")]
        [Tooltip("枠が相手を囲むまで")]
        [SerializeField, Min(0.01f)] float snapTime = 0.16f;
        [Tooltip("囲んでから割れるまで。枠がふるえる")]
        [SerializeField, Min(0.01f)] float struggleTime = 0.26f;

        [Header("見た目")]
        [SerializeField] Color lineColor = new Color(0.62f, 0.72f, 0.9f);
        [Tooltip("ふるえる角度（度）")]
        [SerializeField, Min(0f)] float struggleAngle = 7f;
        [Tooltip("割れた瞬間")]
        [SerializeField] OneShotEffect breakEffect;

        CaptureFrame frame;
        Transform subject;
        Vector3 subjectCenter;

        void Awake()
        {
            frame = GetComponent<CaptureFrame>();
        }

        /// <summary>始める。終わると自分で消える</summary>
        public void Play(Camera view, Bounds bounds, Transform subject)
        {
            this.subject = subject;
            subjectCenter = bounds.center - subject.position;
            frame.Surround(view, bounds);
            frame.Hide();

            Sequence sequence = DOTween.Sequence().SetLink(gameObject);
            sequence.Append(DOTween.To(Snap, 0f, 1f, snapTime).SetEase(Ease.OutBack));
            sequence.Append(DOTween.To(Struggle, 0f, 1f, struggleTime).SetEase(Ease.Linear));
            sequence.OnComplete(Break);
        }

        void Snap(float t)
        {
            frame.SetScale(Mathf.LerpUnclamped(1.7f, 1f, t));
            frame.SetLine(new Color(lineColor.r, lineColor.g, lineColor.b, Mathf.Clamp01(t)));
        }

        void Struggle(float t)
        {
            // だんだん大きくふるえて、広がっていく
            frame.Roll = Mathf.Sin(t * Mathf.PI * 5f) * struggleAngle * t;
            frame.SetScale(1f + 0.12f * t * t);
        }

        void LateUpdate()
        {
            if (subject != null) frame.MoveTo(subject.position + subjectCenter);
        }

        void Break()
        {
            EffectPlayer.PlayAt(breakEffect, transform.position, transform.rotation, frame.Height);
            Destroy(gameObject);
        }
    }
}
