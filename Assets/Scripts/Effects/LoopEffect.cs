using UnityEngine;

namespace FrameBlast.Effects
{
    /// <summary>止めるまで続くエフェクト（体に付いた炎や氷など）。止めると、出ている粒子が消えてから見えなくなる</summary>
    public class LoopEffect : MonoBehaviour
    {
        [Tooltip("出るときに生えて、止めると縮むもの（氷の塊など）。粒子だけなら空でよい")]
        [SerializeField] Transform[] solids = new Transform[0];
        [Tooltip("solids が生える・縮む時間（秒）")]
        [SerializeField, Min(0.01f)] float growTime = 0.14f;

        ParticleSystem[] particles;
        Vector3[] solidScales;
        float grown;
        bool isPlaying;

        void Awake()
        {
            particles = GetComponentsInChildren<ParticleSystem>(true);
            solidScales = new Vector3[solids.Length];
            for (int i = 0; i < solids.Length; i++) solidScales[i] = solids[i].localScale;
        }

        public void Play()
        {
            if (isPlaying) return;
            gameObject.SetActive(true);
            isPlaying = true;
            enabled = true;
            foreach (ParticleSystem particle in particles) particle.Play(false);
            Grow(0f);
        }

        public void Stop()
        {
            if (!isPlaying) return;
            isPlaying = false;
            foreach (ParticleSystem particle in particles) particle.Stop(false, ParticleSystemStopBehavior.StopEmitting);
        }

        void Update()
        {
            Grow(Time.deltaTime / growTime * (isPlaying ? 1f : -1f));
            if (isPlaying || grown > 0f || IsAnyAlive()) return;
            gameObject.SetActive(false);
        }

        void Grow(float step)
        {
            grown = Mathf.Clamp01(grown + step);
            for (int i = 0; i < solids.Length; i++) solids[i].localScale = solidScales[i] * grown;
        }

        bool IsAnyAlive()
        {
            foreach (ParticleSystem particle in particles)
            {
                if (particle.particleCount > 0) return true;
            }
            return false;
        }
    }
}
