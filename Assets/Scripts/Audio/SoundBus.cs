namespace FrameBlast.Audio
{
    /// <summary>音の種類。設定画面の音量は、この種類ごとに変えられる</summary>
    public enum SoundBus
    {
        /// <summary>効果音（操作音も含む）</summary>
        Effects,
        /// <summary>BGM</summary>
        Music,
        /// <summary>環境音（鳥の声・水の音など）</summary>
        Ambience,
        /// <summary>声</summary>
        Voice,
    }
}
