using FrameBlast.Audio;
using FrameBlast.Combat;
using FrameBlast.Effects;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Abilities
{
    /// <summary>【止めるシャッター】飛んでいる弾が「止める」モードの写真に写ると、空中でしばらく止まる。止まっている間は当たらず、ほかの敵の弾を受け止める盾になる。過ぎると続きから飛ぶ。弾（Projectile）か、その子の PhotoSubject と同じところに付ける</summary>
    [RequireComponent(typeof(PhotoSubject))]
    public class ShotPhotoStop : MonoBehaviour
    {
        [SerializeField] CameraAbilityData requiredAbility;
        [Tooltip("止まる時間（秒）。写りの悪い写真のときと、良い写真のとき")]
        [SerializeField] Vector2 stopTime = new Vector2(2f, 4f);
        [SerializeField] StopFrameEffect frame;
        [SerializeField] SoundData stopSound;

        Projectile shot;
        PhotoSubject subject;
        ParticleSystem[] particles;
        Tumble[] tumbles;
        StopFrameEffect shownFrame;
        ShotShield shield;
        bool isStopped;

        void Awake()
        {
            shot = GetComponentInParent<Projectile>();
            subject = GetComponent<PhotoSubject>();
            particles = shot.GetComponentsInChildren<ParticleSystem>();
            tumbles = shot.GetComponentsInChildren<Tumble>();
        }

        void OnEnable() => subject.Exposed += OnExposed;

        void OnDisable()
        {
            subject.Exposed -= OnExposed;
            if (shownFrame != null) shownFrame.Hide();
        }

        void OnExposed(Photo photo)
        {
            if (isStopped || !photo.Carries(requiredAbility)) return;
            float time = photo.AbilityTime(stopTime);
            shot.PauseFor(time);
            SetStopped(true);
            if (subject.TryGetWorldBounds(out Bounds bounds))
            {
                shownFrame = Instantiate(frame);
                shownFrame.Show(bounds, time);
                shield = ShotShield.Create(shot.transform, bounds);
            }
            SoundPlayer.PlayAt(stopSound, transform.position);
        }

        void Update()
        {
            if (isStopped && shot.PauseLeft <= 0f) SetStopped(false);
        }

        void SetStopped(bool stopped)
        {
            isStopped = stopped;
            if (!stopped && shield != null) shield.Remove();
            foreach (Tumble tumble in tumbles) tumble.enabled = !stopped;
            foreach (ParticleSystem particle in particles)
            {
                if (particle == null) continue;
                if (stopped) particle.Pause(false);
                else particle.Play(false);
            }
        }
    }
}
