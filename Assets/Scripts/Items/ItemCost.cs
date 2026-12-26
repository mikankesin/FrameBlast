using System;
using UnityEngine;

namespace FrameBlast.Items
{
    /// <summary>強化などに必要な素材 1 種類と、その数</summary>
    [Serializable]
    public class ItemCost
    {
        [Tooltip("必要な素材")]
        [SerializeField] MaterialItemData material;
        [Tooltip("必要な数")]
        [SerializeField, Min(1)] int count = 1;

        public MaterialItemData Material => material;
        public int Count => count;
    }
}
