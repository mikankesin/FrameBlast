using System;
using UnityEngine;

namespace FrameBlast.Combat
{
    /// <summary>
    /// 属性を受けた相手の状態。いくつか重なることがある。
    /// 下地（属性 1 つにつき 1 種類）は同時に 1 つだけで、別の属性を受けると反応して消える。
    /// 残りは反応でつく効果で、下地とは別に続く。
    /// </summary>
    [Flags]
    public enum ElementCondition
    {
        /// <summary>何もない</summary>
        [InspectorName("なし")] None = 0,
        /// <summary>水びたし（水の下地）</summary>
        [InspectorName("水びたし")] Soaked = 1 << 0,
        /// <summary>燃えている（火の下地）。少しずつ体力が減る</summary>
        [InspectorName("燃えている")] Burning = 1 << 1,
        /// <summary>帯電（雷の下地）。ときどき一瞬ひるむ</summary>
        [InspectorName("帯電")] Charged = 1 << 2,
        /// <summary>冷気（氷の下地）。動きが少し遅くなる</summary>
        [InspectorName("冷気")] Chilled = 1 << 3,
        /// <summary>凍っている。動けず、受けるダメージが増える。火と雷にだけ反応する</summary>
        [InspectorName("凍結")] Frozen = 1 << 4,
        /// <summary>感電している。しびれて動けない</summary>
        [InspectorName("感電")] Shocked = 1 << 5,
        /// <summary>足止め。その場から動けないが、攻撃はしてくる</summary>
        [InspectorName("足止め")] Snared = 1 << 6,
        /// <summary>防御ダウン。受けるダメージが増える</summary>
        [InspectorName("防御ダウン")] Weakened = 1 << 7,
        /// <summary>絡みつき（草の下地）。動きが遅くなる</summary>
        [InspectorName("絡みつき")] Tangled = 1 << 8,
        /// <summary>重圧（重力の下地）。重くなって遅くなり、飛んでいる敵は落ちる</summary>
        [InspectorName("重圧")] Heavy = 1 << 9,
        /// <summary>白飛び（光の下地）。目がくらんで、攻撃を始められない。隠れている敵は姿が出る</summary>
        [InspectorName("白飛び")] Dazzled = 1 << 10,
        /// <summary>影縫い（影の下地）。動きがとても遅くなり、写真の写りが良くなる</summary>
        [InspectorName("影縫い")] ShadowBound = 1 << 11,
        /// <summary>弱点が光っている。そこ（頭）を撮ると、写りがとても良くなる</summary>
        [InspectorName("弱点")] Exposed = 1 << 12,
        /// <summary>焼き付き。付いている下地が長く続き、強くなる</summary>
        [InspectorName("焼き付き")] Etched = 1 << 13,

        /// <summary>下地の全部</summary>
        AnyBase = Soaked | Burning | Charged | Chilled | Tangled | Heavy | Dazzled | ShadowBound,
        /// <summary>動けなくなるものの全部</summary>
        AnyImmobilizing = Frozen | Shocked,
    }
}
