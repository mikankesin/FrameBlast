using System.Collections;
using DG.Tweening;
using FrameBlast.Audio;
using UnityEngine;

namespace FrameBlast.Story
{
    /// <summary>止まっていた時計の針が、少しふるえてから、1 目盛りずつ動き出す（時計塔の場面）</summary>
    public class ClockRestart : MonoBehaviour
    {
        [Tooltip("長い針。同じ動きをさせる")]
        [SerializeField] Transform[] minuteHands = new Transform[0];
        [SerializeField] Transform[] hourHands = new Transform[0];
        [Tooltip("針の回る軸（自分から見た向き）")]
        [SerializeField] Vector3 axis = Vector3.forward;

        [Header("ふるえ")]
        [SerializeField, Min(0f)] float trembleTime = 1.2f;
        [SerializeField, Min(0f)] float trembleAngle = 1.5f;

        [Header("動き出してから")]
        [Tooltip("長い針が 1 度に進む角度（度）。1 目盛りは 6 度")]
        [SerializeField] float stepAngle = 6f;
        [SerializeField, Min(0.05f)] float stepInterval = 0.8f;
        [SerializeField, Min(0.01f)] float stepTime = 0.22f;
        [SerializeField] SoundData tickSound;

        /// <summary>針を動かし始める。止めるには、このオブジェクトを消す</summary>
        public void Begin() => StartCoroutine(Run());

        IEnumerator Run()
        {
            Quaternion[] minutes = Rotations(minuteHands);
            Quaternion[] hours = Rotations(hourHands);
            for (float time = 0f; time < trembleTime; time += Time.deltaTime)
            {
                float angle = Mathf.Sin(time * 38f) * trembleAngle * (time / trembleTime);
                Turn(minuteHands, minutes, angle);
                yield return null;
            }
            float turned = 0f;
            while (true)
            {
                float from = turned;
                turned += stepAngle;
                SoundPlayer.Play(tickSound);
                DOVirtual.Float(from, turned, stepTime, angle =>
                {
                    Turn(minuteHands, minutes, angle);
                    Turn(hourHands, hours, angle / 12f);
                }).SetEase(Ease.OutBack).SetLink(gameObject);
                yield return new WaitForSeconds(stepInterval);
            }
        }

        static Quaternion[] Rotations(Transform[] hands) => System.Array.ConvertAll(hands, hand => hand.localRotation);

        void Turn(Transform[] hands, Quaternion[] starts, float angle)
        {
            for (int i = 0; i < hands.Length; i++) hands[i].localRotation = starts[i] * Quaternion.AngleAxis(angle, axis);
        }
    }
}
