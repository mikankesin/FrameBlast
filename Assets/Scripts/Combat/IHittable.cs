namespace FrameBlast.Combat
{
    /// <summary>攻撃を受けられるもの。敵（CombatTarget）とプレイヤー（PlayerHitReceiver）が持つ</summary>
    public interface IHittable
    {
        void ReceiveHit(Hit hit);
    }
}
