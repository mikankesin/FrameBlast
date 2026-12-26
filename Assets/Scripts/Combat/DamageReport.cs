namespace FrameBlast.Combat
{
    /// <summary>敵が受けたダメージの知らせ。画面に数字を出すのに使う</summary>
    public readonly struct DamageReport
    {
        /// <summary>受けた相手</summary>
        public readonly CombatTarget Target;
        /// <summary>減った量（反応や守りで変わったあと）</summary>
        public readonly float Amount;
        /// <summary>属性</summary>
        public readonly Element Element;
        /// <summary>反応や守りで何倍になったか（1 でそのまま）</summary>
        public readonly float Multiplier;
        /// <summary>燃えているときのように、少しずつ減ったものか</summary>
        public readonly bool IsOverTime;
        /// <summary>このダメージを出した属性の反応。なければ null</summary>
        public readonly ElementReaction Reaction;

        public DamageReport(CombatTarget target, float amount, Element element, float multiplier, bool isOverTime, ElementReaction reaction = null)
        {
            Target = target;
            Amount = amount;
            Element = element;
            Multiplier = multiplier;
            IsOverTime = isOverTime;
            Reaction = reaction;
        }
    }
}
