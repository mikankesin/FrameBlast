using System.Collections.Generic;
using UnityEngine;

namespace FrameBlast.Audio
{
    /// <summary>
    /// BGM を流す。曲を替えるときは、前の曲を小さくしながら、次の曲を大きくする。
    /// シーンが替わっても残るので、同じ曲ならロード中も途切れない。
    /// </summary>
    public class MusicPlayer : MonoBehaviour
    {
        /// <summary>重なる曲の数の上限（替わる途中に、さらに替わることがある）</summary>
        const int TrackCount = 4;
        /// <summary>1 フレームで進める時間の上限（秒）。読み込みで止まったときに、音が急に変わらないようにする</summary>
        const float MaxStep = 0.05f;
        /// <summary>同じ曲のまま、大きさだけ変えるときの速さ（1 秒あたり）</summary>
        const float LevelSpeed = 0.5f;

        class Track
        {
            public AudioSource Source;
            public MusicData Data;
            /// <summary>曲の入れ替えのための大きさ（0〜1）</summary>
            public float Fade;
            public float FadeTarget;
            /// <summary>曲ごとに決めた大きさ</summary>
            public float Level;
            /// <summary>最後に見た再生位置（秒）。まだ鳴り始めていなければマイナス</summary>
            public float Position;
        }

        static MusicPlayer instance;

        readonly Track[] tracks = new Track[TrackCount];
        readonly Dictionary<MusicData, float> resumeTimes = new Dictionary<MusicData, float>();
        Track current;
        float fadeTime = 1f;

        /// <summary>music に替える。もう流れていれば、そのまま続ける。曲が決まっていなければ何もしない</summary>
        public static void Play(MusicData music, float fadeTime = 2f)
        {
            if (music == null || music.Clip == null) return;
            if (instance == null)
            {
                GameObject holder = new GameObject(nameof(MusicPlayer));
                DontDestroyOnLoad(holder);
                instance = holder.AddComponent<MusicPlayer>();
            }
            instance.Change(music, fadeTime);
        }

        /// <summary>流れている曲を、小さくしながら止める</summary>
        public static void Stop(float fadeTime = 2f)
        {
            if (instance == null || instance.current == null) return;
            instance.Remember(instance.current);
            instance.fadeTime = Mathf.Max(0.01f, fadeTime);
            foreach (Track track in instance.tracks) track.FadeTarget = 0f;
            instance.current = null;
        }

        void Awake()
        {
            for (int i = 0; i < TrackCount; i++)
            {
                AudioSource source = gameObject.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.spatialBlend = 0f;
                // 効果音がたくさん鳴っても、BGM が途切れないようにする
                source.priority = 0;
                tracks[i] = new Track { Source = source };
            }
        }

        void Change(MusicData music, float time)
        {
            if (current != null && current.Data == music) return;
            fadeTime = Mathf.Max(0.01f, time);
            if (current != null)
            {
                Remember(current);
                if (current.Data.Clip == music.Clip)
                {
                    // 同じ曲なら、流したまま大きさだけ合わせる
                    current.Data = music;
                    return;
                }
            }

            foreach (Track track in tracks) track.FadeTarget = 0f;
            bool first = current == null;
            float startTime = 0f;
            if (music.Resumes) resumeTimes.TryGetValue(music, out startTime);
            StartTrack(music, startTime, first ? 1f : 0f);
        }

        void Remember(Track track)
        {
            if (track.Data.Resumes) resumeTimes[track.Data] = track.Source.time;
        }

        void StartTrack(MusicData music, float startTime, float fade)
        {
            Track track = FreeTrack();
            track.Data = music;
            track.Fade = fade;
            track.FadeTarget = 1f;
            track.Level = music.Volume;
            track.Source.clip = music.Clip;
            track.Source.loop = music.LoopOverlap <= 0f;
            track.Source.time = Mathf.Clamp(startTime, 0f, Mathf.Max(0f, music.Clip.length - music.LoopOverlap - 1f));
            ApplyVolume(track);
            track.Position = -1f;
            track.Source.Play();
            current = track;
        }

        /// <summary>空いているもの。なければ、いちばん小さく鳴っているもの</summary>
        Track FreeTrack()
        {
            Track quietest = null;
            foreach (Track track in tracks)
            {
                if (track == current) continue;
                if (!track.Source.isPlaying) return track;
                if (quietest == null || track.Fade < quietest.Fade) quietest = track;
            }
            return quietest;
        }

        void Update()
        {
            float step = Mathf.Min(Time.unscaledDeltaTime, MaxStep);
            foreach (Track track in tracks)
            {
                if (!track.Source.isPlaying) continue;
                if (track.Source.time > 0f) track.Position = track.Source.time;
                track.Fade = Mathf.MoveTowards(track.Fade, track.FadeTarget, step / fadeTime);
                track.Level = Mathf.MoveTowards(track.Level, track.Data.Volume, step * LevelSpeed);
                ApplyVolume(track);
                if (track.Fade <= 0f && track.FadeTarget <= 0f) track.Source.Stop();
            }

            if (current == null || current.Source.loop) return;
            // 曲は読みながら流すので、Play を呼んでから鳴り始めるまでに少し間がある。それを曲の終わりとまちがえない
            if (current.Position < 0f) return;
            bool ending = !current.Source.isPlaying || current.Position >= current.Data.Clip.length - current.Data.LoopOverlap;
            // 前のくり返しは、小さくせずに最後まで流しきる
            if (ending) StartTrack(current.Data, 0f, 1f);
        }

        static void ApplyVolume(Track track) => track.Source.volume = track.Fade * track.Level * AudioVolume.Of(SoundBus.Music);
    }
}
