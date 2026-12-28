namespace FrameBlast.Combat
{
    /// <summary>
    /// 3 色をまとめて撃ったときの技。同じまとめ撃ちの弾が、みんなで 1 つを持つ。
    /// 最初に敵に当たった 1 発が技を起こし、残りの弾は、色を付けず反応もしない。
    /// </summary>
    public class ElementBlend
    {
        readonly ElementReaction reaction;
        bool isUsed;

        public ElementBlend(ElementReaction reaction) => this.reaction = reaction;

        /// <summary>まだなら、技を起こす。もう起きていれば null</summary>
        public ElementReaction Take()
        {
            if (isUsed) return null;
            isUsed = true;
            return reaction;
        }
    }
}
