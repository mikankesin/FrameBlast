using System.Collections.Generic;
using UnityEngine;

namespace FrameBlast.Audio
{
    /// <summary>
    /// 効果音を鳴らす。どこからでも SoundPlayer.Play(音) で呼べる。
    /// AudioSource をいくつか作っておいて使い回す。シーンが替わっても残り、鳴っている音は途切れない。
    /// </summary>
    public class SoundPlayer : MonoBehaviour
    {
        /// <summary>同時に鳴らせる数。足りなくなったら、いちばん前に鳴らし始めた音を止めて使う</summary>
        const int SourceCount = 32;

        /// <summary>前に鳴らしたときの記録</summary>
        class History
        {
            public float Time = float.NegativeInfinity;
            public int Clip = -1;
        }

        static SoundPlayer instance;

        readonly Dictionary<SoundData, History> histories = new Dictionary<SoundData, History>();
        readonly AudioSource[] sources = new AudioSource[SourceCount];
        readonly float[] startTimes = new float[SourceCount];
        AudioListener listener;

        static SoundPlayer Instance
        {
            get
            {
                if (instance == null)
                {
                    GameObject holder = new GameObject(nameof(SoundPlayer));
                    DontDestroyOnLoad(holder);
                    instance = holder.AddComponent<SoundPlayer>();
                }
                return instance;
            }
        }

        /// <summary>場所のない音として鳴らす（画面の操作・プレイヤー自身の音など）</summary>
        public static void Play(SoundData sound)
        {
            if (sound != null && sound.ClipCount > 0) Instance.PlayClip(sound, null, 0f);
        }

        /// <summary>position から聞こえるように鳴らす。遠くて聞こえないときは鳴らさない</summary>
        /// <param name="delay">鳴らすまでの時間（秒）</param>
        public static void PlayAt(SoundData sound, Vector3 position, float delay = 0f)
        {
            if (sound != null && sound.ClipCount > 0) Instance.PlayClip(sound, position, delay);
        }

        void Awake()
        {
            for (int i = 0; i < SourceCount; i++)
            {
                GameObject holder = new GameObject("Source");
                holder.transform.SetParent(transform);
                AudioSource source = holder.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.dopplerLevel = 0f;
                source.rolloffMode = AudioRolloffMode.Linear;
                sources[i] = source;
            }
        }

        void PlayClip(SoundData sound, Vector3? position, float delay)
        {
            if (!histories.TryGetValue(sound, out History history)) histories.Add(sound, history = new History());
            if (Time.unscaledTime - history.Time < sound.MinInterval) return;
            if (position.HasValue && !CanHear(position.Value, sound.FarDistance)) return;

            history.Time = Time.unscaledTime;
            history.Clip = NextClip(sound, history.Clip);
            AudioClip clip = sound.ClipAt(history.Clip);
            if (clip == null) return;

            AudioSource source = TakeSource();
            source.transform.position = position ?? Vector3.zero;
            source.spatialBlend = position.HasValue ? 1f : 0f;
            source.minDistance = sound.NearDistance;
            source.maxDistance = sound.FarDistance;
            source.clip = clip;
            source.pitch = sound.RandomPitch();
            source.volume = sound.Volume * AudioVolume.Of(sound.Bus);
            if (delay > 0f) source.PlayDelayed(delay);
            else source.Play();
        }

        /// <summary>次に鳴らすもの。前と同じものは避ける</summary>
        static int NextClip(SoundData sound, int last)
        {
            if (sound.ClipCount == 1) return 0;
            if (last < 0 || last >= sound.ClipCount) return Random.Range(0, sound.ClipCount);
            return (last + Random.Range(1, sound.ClipCount)) % sound.ClipCount;
        }

        bool CanHear(Vector3 position, float distance)
        {
            // シーンが替わると、聞く側（カメラ）も替わる
            if (listener == null || !listener.isActiveAndEnabled) listener = FindFirstObjectByType<AudioListener>();
            return listener == null || (listener.transform.position - position).sqrMagnitude < distance * distance;
        }

        AudioSource TakeSource()
        {
            int oldest = 0;
            for (int i = 0; i < SourceCount; i++)
            {
                if (!sources[i].isPlaying)
                {
                    oldest = i;
                    break;
                }
                if (startTimes[i] < startTimes[oldest]) oldest = i;
            }
            startTimes[oldest] = Time.unscaledTime;
            return sources[oldest];
        }
    }
}
