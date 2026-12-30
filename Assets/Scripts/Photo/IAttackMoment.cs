namespace FrameBlast.Photography
{
    /// <summary>攻撃している瞬間があるもの（敵）。PhotoSubject と同じところか、その親に付ける</summary>
    public interface IAttackMoment
    {
        /// <summary>今、攻撃しているか（構えてから、終わるまで）</summary>
        bool IsAttacking { get; }
    }
}
