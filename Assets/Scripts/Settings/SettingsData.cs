using System;

namespace FrameBlast.Settings
{
    /// <summary>設定の中身。初期値が「初期設定」になる</summary>
    [Serializable]
    public class SettingsData
    {
        /// <summary>frameRate がこの値なら、画面の更新に合わせる（垂直同期）</summary>
        public const int MatchDisplay = 0;
        /// <summary>frameRate がこの値なら、上限なし</summary>
        public const int Unlimited = -1;

        /// <summary>音量の最大。0 なら鳴らない</summary>
        public const int MaxVolume = 10;

        /// <summary>見回しの速さ（ふだん）</summary>
        public float lookSpeed = 1f;
        /// <summary>見回しの速さ（構えている間）</summary>
        public float aimLookSpeed = 1f;
        /// <summary>上下の見回しを逆にするか</summary>
        public bool invertY;
        /// <summary>構えるボタンを、押すたびに切り替えるか。false なら、押している間だけ構える</summary>
        public bool toggleAim;
        /// <summary>能力のモードで撮ったら、「ふつう」に戻すか</summary>
        public bool returnsToNormalMode = true;

        /// <summary>画質（Quality Settings の番号。0 がいちばんきれい）</summary>
        public int quality;
        public bool fullscreen = true;
        /// <summary>解像度。0 なら、画面と同じ大きさ</summary>
        public int width;
        public int height;
        public int frameRate = MatchDisplay;

        /// <summary>全体の音量。ほかの音量すべてにかかる</summary>
        public int masterVolume = MaxVolume;
        public int musicVolume = MaxVolume;
        public int effectsVolume = MaxVolume;
        public int ambienceVolume = MaxVolume;
        public int voiceVolume = MaxVolume;
    }
}
