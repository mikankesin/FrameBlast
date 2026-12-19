using FrameBlast.Combat;

namespace FrameBlast.Photography
{
    /// <summary>
    /// 1 枚の写真。撮った瞬間に、何がどう写っていたかを記録する。
    /// ・共通：被写体・種類・属性・写りの良さ
    /// ・モンスターのときだけ：部位・撮った方向・撮った高さ
    /// </summary>
    public class Photo
    {
        /// <summary>主役として写った被写体</summary>
        public SubjectData Subject { get; }
        /// <summary>被写体の種類</summary>
        public SubjectKind Kind => Subject.Kind;
        /// <summary>被写体の属性</summary>
        public Element Element => Subject.Element;
        /// <summary>写りの良さ（0〜1）。撃ったときの強さになる</summary>
        public float Quality { get; }
        /// <summary>写っていた部位（モンスター以外は None）</summary>
        public BodyPart Part { get; }
        /// <summary>どちら側から撮ったか（モンスターのときに使う）</summary>
        public ShotDirection Direction { get; }
        /// <summary>どの高さから撮ったか（モンスターのときに使う）</summary>
        public ShotElevation Elevation { get; }
        /// <summary>撮った時刻（ゲーム開始からの秒）</summary>
        public float TakenAt { get; }

        public Photo(SubjectData subject, float quality, BodyPart part, ShotDirection direction, ShotElevation elevation, float takenAt)
        {
            Subject = subject;
            Quality = quality;
            Part = part;
            Direction = direction;
            Elevation = elevation;
            TakenAt = takenAt;
        }
    }
}
