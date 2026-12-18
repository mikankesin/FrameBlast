namespace FrameBlast.Photography
{
    /// <summary>被写体が持つ属性。写真を撃つと、当たった相手や場所にこの属性を与える</summary>
    public enum Element
    {
        /// <summary>属性なし</summary>
        None,
        /// <summary>水（水びたし）</summary>
        Water,
        /// <summary>火（燃える・乾かす）</summary>
        Fire,
        /// <summary>雷（しびれる・機械を動かす）</summary>
        Thunder,
        /// <summary>氷（凍る・足場を作る）</summary>
        Ice,
    }
}
