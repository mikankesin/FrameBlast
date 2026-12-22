using UnityEngine;

namespace FrameBlast.Items
{
    /// <summary>素材。カメラの部品の強化やクラフトに使う</summary>
    [CreateAssetMenu(fileName = "Material", menuName = "FrameBlast/素材")]
    public class MaterialItemData : StackableItemData
    {
        [Tooltip("お店に 1 個売ったときのコイン。0 なら売れない")]
        [SerializeField, Min(0)] int sellPrice;

        public int SellPrice => sellPrice;
    }
}
