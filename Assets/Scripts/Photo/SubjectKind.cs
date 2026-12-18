namespace FrameBlast.Photography
{
    /// <summary>被写体の種類。種類によって、写真に記録するものと撃ったときの効果が変わる</summary>
    public enum SubjectKind
    {
        /// <summary>モンスター。部位と撮った角度を記録し、構図どおりの攻撃になる</summary>
        Monster,
        /// <summary>攻撃（ブレスなど）。撃つと、その攻撃をコピーして出す</summary>
        Attack,
        /// <summary>環境（水たまり・たき火など）。撃つと、属性を与えたり仕掛けを動かしたりする</summary>
        Environment,
    }
}
