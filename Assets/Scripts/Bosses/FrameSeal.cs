namespace FrameBlast.Bosses
{
    /// <summary>【思い出の守り人】がまとう思い出。それぞれ、ちがうカメラの能力で割れる</summary>
    public enum FrameSeal
    {
        None,
        /// <summary>属性をまとう。ちがう属性を当てて反応させる（色を混ぜる現像液）</summary>
        Color,
        /// <summary>姿を消す。見つけて撮る（見通しのレンズ）</summary>
        Veil,
        /// <summary>動きを失っている。回る写真を当てて、動きを移す（動きを移すフィルム）</summary>
        Motion,
        /// <summary>時間を進め続ける。攻撃の瞬間を撮って止める（止めるシャッター）</summary>
        Still,
    }
}
