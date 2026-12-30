using UnityEngine;

namespace FrameBlast.Enemies
{
    /// <summary>吸い込み渦の見た目。中心へ吸い込まれる粒と、地面で回る渦の模様</summary>
    public class VortexView : MonoBehaviour
    {
        static readonly int ColorId = Shader.PropertyToID("_Color");

        [SerializeField] ParticleSystem[] particles = new ParticleSystem[0];
        [Tooltip("地面で回る模様。半径 1 m の大きさで作っておく")]
        [SerializeField] Transform swirl;
        [SerializeField] Renderer[] tintRenderers = new Renderer[0];
        [SerializeField] float turnSpeed = -150f;
        [SerializeField, Min(0f)] float brightness = 1.2f;
        [SerializeField, Min(0.05f)] float fadeTime = 0.4f;

        MaterialPropertyBlock block;
        Color color;
        float age;
        float stopTime = float.PositiveInfinity;

        /// <summary>出す。radius は、吸い込む広さ（m）</summary>
        public void Show(float radius, Color tint)
        {
            block = new MaterialPropertyBlock();
            color = tint * brightness;
            swirl.localScale = Vector3.one * radius;
            foreach (ParticleSystem p in particles)
            {
                ParticleSystem.ShapeModule shape = p.shape;
                shape.radius = radius * 0.85f;
                p.Play();
            }
            Apply();
        }

        /// <summary>止める。残った粒は、自然に消える</summary>
        public void Stop()
        {
            stopTime = age;
            foreach (ParticleSystem p in particles) p.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            Destroy(gameObject, 1.5f);
        }

        void Update()
        {
            age += Time.deltaTime;
            swirl.Rotate(0f, turnSpeed * Time.deltaTime, 0f, Space.World);
            Apply();
        }

        void Apply()
        {
            float level = Mathf.Clamp01(age / fadeTime) * Mathf.Clamp01(1f - (age - stopTime) / fadeTime);
            foreach (Renderer r in tintRenderers)
            {
                r.GetPropertyBlock(block);
                block.SetColor(ColorId, color * level);
                r.SetPropertyBlock(block);
            }
        }
    }
}
