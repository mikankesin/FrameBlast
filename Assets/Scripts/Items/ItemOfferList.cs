using System.Collections.Generic;
using UnityEngine;

namespace FrameBlast.Items
{
    /// <summary>お店の品ぞろえ、または作業台のレシピの一覧。並べた順に画面に出る</summary>
    [CreateAssetMenu(fileName = "Offers", menuName = "FrameBlast/品ぞろえ・レシピ")]
    public class ItemOfferList : ScriptableObject
    {
        [SerializeField] ItemOffer[] offers = new ItemOffer[0];

        public IReadOnlyList<ItemOffer> Offers => offers;
    }
}
