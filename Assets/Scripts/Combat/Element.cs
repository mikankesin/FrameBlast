using UnityEngine;

namespace FrameBlast.Combat
{
    /// <summary>被写体が持つ属性。写真を撃つと、当たった相手や場所にこの属性を与える</summary>
    public enum Element
    {
        /// <summary>属性なし</summary>
        [InspectorName("なし")] None,
        /// <summary>水（水びたし）</summary>
        [InspectorName("水")] Water,
        /// <summary>火（燃える・乾かす）</summary>
        [InspectorName("火")] Fire,
        /// <summary>雷（しびれる・機械を動かす）</summary>
        [InspectorName("雷")] Thunder,
        /// <summary>氷（凍る・足場を作る）</summary>
        [InspectorName("氷")] Ice,
        // 番号で保存しているので、足すときは最後に足す（並べ替えない）
        /// <summary>草（絡みつく）</summary>
        [InspectorName("草")] Leaf,
        /// <summary>重力（重くなる・引き寄せる）</summary>
        [InspectorName("重力")] Gravity,
        /// <summary>光（目がくらむ・隠れたものを照らす）</summary>
        [InspectorName("光")] Light,
        /// <summary>影（影を縫いとめる・ほかの色を焼き付ける）</summary>
        [InspectorName("影")] Shadow,
    }
}
