using FrameBlast.Settings;
using UnityEngine;

namespace FrameBlast.Audio
{
    /// <summary>鳴り続ける音（水辺・鳥の声・羽の音など）。sound の音が空なら、何もしない</summary>
    public class LoopSound : MonoBehaviour
    {
        [SerializeField] SoundData sound;
        [Tooltip("この場所から聞こえるようにするか。オフなら、どこにいても同じ大きさで聞こえる")]
        [SerializeField] bool hasPosition = true;

        AudioSource source;

        void OnEnable()
        {
            if (sound == null || sound.ClipCount == 0) return;
            AudioClip clip = sound.ClipAt(Random.Range(0, sound.ClipCount));
            if (clip == null) return;

            if (source == null) source = CreateSource();
            source.clip = clip;
            source.pitch = sound.RandomPitch();
            // 同じ音を並べて置いても、そろって聞こえないように、途中から始める
            source.time = Random.Range(0f, clip.length * 0.9f);
            ApplyVolume();
            source.Play();
            GameSettings.Changed += ApplyVolume;
        }

        void OnDisable()
        {
            GameSettings.Changed -= ApplyVolume;
            if (source != null) source.Stop();
        }

        AudioSource CreateSource()
        {
            AudioSource created = gameObject.AddComponent<AudioSource>();
            created.playOnAwake = false;
            created.loop = true;
            created.dopplerLevel = 0f;
            created.spatialBlend = hasPosition ? 1f : 0f;
            created.rolloffMode = AudioRolloffMode.Linear;
            created.minDistance = sound.NearDistance;
            created.maxDistance = sound.FarDistance;
            return created;
        }

        void ApplyVolume() => source.volume = sound.Volume * AudioVolume.Of(sound.Bus);

        void OnDrawGizmosSelected()
        {
            if (sound == null || !hasPosition) return;
            Gizmos.color = new Color(0.4f, 0.8f, 1f, 0.8f);
            Gizmos.DrawWireSphere(transform.position, sound.FarDistance);
        }
    }
}
