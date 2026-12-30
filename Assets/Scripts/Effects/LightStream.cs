using UnityEngine;

namespace FrameBlast.Effects
{
    /// <summary>
    /// 光の粒が、出たところから target へ吸い寄せられていく流れ。粒は、寿命がなくなるときに着く。
    /// 出る場所・量・色は、同じオブジェクトの ParticleSystem で決める（Simulation Space は World）。
    /// </summary>
    [RequireComponent(typeof(ParticleSystem))]
    public class LightStream : MonoBehaviour
    {
        [Tooltip("粒が集まるところ")]
        [SerializeField] Transform target;
        [Tooltip("寿命のどこから引き寄せ始めるか（0〜1）。それまでは、出たときの勢いでただよう")]
        [SerializeField, Range(0f, 0.95f)] float pullFrom = 0.3f;

        ParticleSystem source;
        ParticleSystem.Particle[] particles;

        /// <summary>止めてから、最後の粒が着くまでの時間（秒）</summary>
        public float Lifetime => source.main.startLifetime.constantMax;

        void Awake()
        {
            source = GetComponent<ParticleSystem>();
            particles = new ParticleSystem.Particle[source.main.maxParticles];
        }

        public void Play() => source.Play();

        /// <summary>新しい粒を出すのをやめる。出ている粒は、着くまで動く</summary>
        public void Stop() => source.Stop(true, ParticleSystemStopBehavior.StopEmitting);

        public void Clear() => source.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        void LateUpdate()
        {
            int count = source.GetParticles(particles);
            if (count == 0) return;
            Vector3 goal = target.position;
            for (int i = 0; i < count; i++)
            {
                float left = particles[i].remainingLifetime;
                float age = 1f - left / particles[i].startLifetime;
                if (age < pullFrom) continue;
                // 初めはゆっくり、だんだん速く。残りの時間で割るので、寿命がなくなるときに着く
                float pull = (age - pullFrom) / (1f - pullFrom) * 2f;
                float step = left > 0f ? Time.deltaTime / left * pull : 1f;
                particles[i].position = Vector3.Lerp(particles[i].position, goal, step);
            }
            source.SetParticles(particles, count);
        }
    }
}
