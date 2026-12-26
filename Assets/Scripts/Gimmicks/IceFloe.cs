using FrameBlast.Audio;
using FrameBlast.Combat;
using FrameBlast.Effects;
using UnityEngine;

namespace FrameBlast.Gimmicks
{
    /// <summary>水面に張った氷。乗れる。時間がたつか、火が当たると、小さく震えてから溶ける</summary>
    public class IceFloe : MonoBehaviour, IHittable
    {
        [Tooltip("氷の見た目と当たり判定")]
        [SerializeField] Transform body;
        [Tooltip("氷の半径（m）")]
        [SerializeField, Min(0.1f)] float radius = 1.5f;
        [SerializeField, Min(0.01f)] float growTime = 0.25f;
        [Tooltip("溶ける前に、震えて知らせる時間（秒）")]
        [SerializeField, Min(0f)] float warningTime = 2f;
        [SerializeField, Min(0.01f)] float meltTime = 0.5f;
        [SerializeField] OneShotEffect freezeEffect;
        [SerializeField] SoundData freezeSound;
        [SerializeField] SoundData meltSound;

        float age;
        float meltAt;
        bool melting;

        public float Radius => radius;

        /// <summary>今から seconds 秒は残るようにする</summary>
        public void Extend(float seconds)
        {
            if (!melting) meltAt = Mathf.Max(meltAt, Time.time + seconds);
        }

        public void ReceiveHit(Hit hit)
        {
            if (hit.Element == Element.Fire) meltAt = Mathf.Min(meltAt, Time.time);
            else if (hit.Element == Element.Ice) Extend(Mathf.Lerp(9f, 18f, hit.Potency));
        }

        void Start()
        {
            body.localScale = Vector3.zero;
            EffectPlayer.PlayAt(freezeEffect, transform.position, Quaternion.identity, 1.2f);
            SoundPlayer.PlayAt(freezeSound, transform.position);
        }

        void Update()
        {
            age += Time.deltaTime;
            float left = meltAt - Time.time;
            if (left <= 0f && !melting)
            {
                melting = true;
                SoundPlayer.PlayAt(meltSound, transform.position);
            }

            float grown = Mathf.Clamp01(age / growTime);
            float size = grown * (2f - grown);
            if (melting) size *= 1f - Mathf.Clamp01(-left / meltTime);
            // 上下に縮めると、上に乗っている人が細かく揺れるので、横にだけ広げて縮める
            body.localScale = new Vector3(Mathf.Max(size, 0.01f), 1f, Mathf.Max(size, 0.01f));

            // 乗っている人を揺らさないよう、向きだけを小さく震わせる
            float shake = !melting && left < warningTime ? Mathf.Sin(Time.time * 45f) * 1.2f * (1f - left / warningTime) : 0f;
            body.localRotation = Quaternion.Euler(0f, shake, 0f);

            if (melting && -left >= meltTime) Destroy(gameObject);
        }
    }
}
