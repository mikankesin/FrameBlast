using System;

namespace FrameBlast.Decorations
{
    /// <summary>
    /// 写真のフレーム 1 つ。絵をそのまま重ねるもの（image）と、柄・色・太さなどを選んで作るもの（pattern）がある。
    /// そのままセーブに残るので、項目の名前は変えない。
    /// </summary>
    [Serializable]
    public class DecoFrame
    {
        /// <summary>重ねる絵の id（DecoSet）。柄から作ったものなら空</summary>
        public string image = "";
        /// <summary>柄の id（DecoSet）。絵を重ねるものなら空</summary>
        public string pattern = "";
        /// <summary>地の色の番号（DecoSet.Colors）</summary>
        public int baseColor;
        /// <summary>柄の色の番号（DecoSet.Colors）</summary>
        public int patternColor;
        /// <summary>太さ（0〜1）</summary>
        public float width = 0.4f;
        /// <summary>内側の角の丸み（0〜1）</summary>
        public float round = 0.4f;
        public DecoEdge edge;
        /// <summary>四隅に付けるスタンプの id。付けなければ空</summary>
        public string corner = "";

        public bool IsImage => !string.IsNullOrEmpty(image);
        /// <summary>フレームなしか</summary>
        public bool IsNone => !IsImage && string.IsNullOrEmpty(pattern);

        public DecoFrame Clone() => (DecoFrame)MemberwiseClone();

        /// <summary>見た目が同じか</summary>
        public bool Matches(DecoFrame other)
        {
            if (IsNone || other.IsNone) return IsNone && other.IsNone;
            if (IsImage || other.IsImage) return image == other.image;
            return pattern == other.pattern && baseColor == other.baseColor && patternColor == other.patternColor
                && width == other.width && round == other.round && edge == other.edge && corner == other.corner;
        }
    }
}
