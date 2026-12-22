using FrameBlast.Settings;

namespace FrameBlast.Audio
{
    /// <summary>設定画面の音量から、実際に鳴らす大きさ（0〜1）を決める</summary>
    public static class AudioVolume
    {
        public static float Of(SoundBus bus)
        {
            SettingsData settings = GameSettings.Current;
            return ToAmplitude(settings.masterVolume) * ToAmplitude(Level(settings, bus));
        }

        static int Level(SettingsData settings, SoundBus bus)
        {
            switch (bus)
            {
                case SoundBus.Music: return settings.musicVolume;
                case SoundBus.Ambience: return settings.ambienceVolume;
                case SoundBus.Voice: return settings.voiceVolume;
                default: return settings.effectsVolume;
            }
        }

        /// <summary>耳には大きさの変化が弱く聞こえるので、2 乗して、目盛りどおりに変わったと感じるようにする</summary>
        static float ToAmplitude(int level)
        {
            float t = level / (float)SettingsData.MaxVolume;
            return t * t;
        }
    }
}
