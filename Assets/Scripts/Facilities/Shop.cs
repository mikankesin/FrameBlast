using FrameBlast.Items;
using UnityEngine;

namespace FrameBlast.Facilities
{
    /// <summary>お店。商品を買う・写真と素材を売る</summary>
    public class Shop : Facility
    {
        [Tooltip("売っているもの")]
        [SerializeField] ItemOfferList goods;

        public ItemOfferList Goods => goods;
    }
}
