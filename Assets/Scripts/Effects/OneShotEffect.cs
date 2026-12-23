using System;
using UnityEngine;

namespace FrameBlast.Effects
{
    /// <summary>
    /// 出して終わるエフェクト。プレハブに付け、EffectPlayer.PlayAt で出す。
    /// 子の粒子をまとめて再生し、時間がたつと消えて、次に使い回される。
    /// </summary>
    public class OneShotEffect : MonoBehaviour
    {
        static readonly int ColorId = Shader.PropertyToID("_Color");
        static MaterialPropertyBlock block;

        [Tooltip("出してから消えるまでの時間（秒）。粒子が全部消えるより長くする")]
        [SerializeField, Min(0.05f)] float lifetime = 1.5f;
        [Tooltip("カメラがこれより近いときは出さない（m）。一人称のときに、画面が光で埋まるのを防ぐ")]
        [SerializeField, Min(0f)] float minCameraDistance = 1.5f;
        [Tooltip("カメラがこれより遠いときは出さない（m）")]
        [SerializeField, Min(1f)] float maxCameraDistance = 80f;

        [Tooltip("出すときに渡された色に染めるもの（技の属性の色など）")]
        [SerializeField] Renderer[] tintRenderers = new Renderer[0];

        ParticleSystem[] particles;
        Vector3 baseScale;
        float age;
        Action<OneShotEffect> finished;

        void Awake()
        {
            particles = GetComponentsInChildren<ParticleSystem>(true);
            baseScale = transform.localScale;
        }

        /// <summary>カメラからの距離が、出してよい範囲にあるか</summary>
        public bool IsVisibleFrom(Vector3 camera, Vector3 position)
        {
            float distance = (camera - position).sqrMagnitude;
            return distance >= minCameraDistance * minCameraDistance && distance <= maxCameraDistance * maxCameraDistance;
        }

        /// <summary>出す。消えるときに onFinished を呼ぶ</summary>
        public void Play(Vector3 position, Quaternion rotation, float scale, Color tint, Action<OneShotEffect> onFinished)
        {
            Tint(tint);
            finished = onFinished;
            age = 0f;
            transform.SetPositionAndRotation(position, rotation);
            transform.localScale = baseScale * scale;
            gameObject.SetActive(true);
            foreach (ParticleSystem particle in particles)
            {
                particle.Clear(false);
                particle.Play(false);
            }
        }

        void Tint(Color color)
        {
            block ??= new MaterialPropertyBlock();
            foreach (Renderer r in tintRenderers)
            {
                r.GetPropertyBlock(block);
                block.SetColor(ColorId, color);
                r.SetPropertyBlock(block);
            }
        }

        void Update()
        {
            age += Time.deltaTime;
            if (age < lifetime) return;
            gameObject.SetActive(false);
            finished?.Invoke(this);
        }
    }
}
