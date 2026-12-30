using FrameBlast.Items;
using UnityEngine;

namespace FrameBlast.Facilities
{
    /// <summary>作業台。素材からアイテムを作る・カメラの部品を強化する・技の写真に、写真を合成する</summary>
    public class Workbench : Facility
    {
        [Tooltip("作れるもの")]
        [SerializeField] ItemOfferList recipes;

        public ItemOfferList Recipes => recipes;
    }
}
