namespace FrameBlast.Combat
{
    /// <summary>
    /// 攻撃が当たる前に、中身を変えるもの（甲羅で守ってダメージを減らすなど）。
    /// CombatTarget と同じオブジェクトに付けると使われる。
    /// </summary>
    public interface IHitFilter
    {
        Hit Filter(Hit hit);
    }
}
