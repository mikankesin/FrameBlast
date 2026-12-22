using System;
using UnityEngine;

namespace FrameBlast.Items
{
    /// <summary>倒したときに落とすもの 1 種類と、その確率と数</summary>
    [Serializable]
    public class ItemDrop
    {
        [SerializeField] ItemData item;
        [Tooltip("落とす確率（1 = 必ず）")]
        [SerializeField, Range(0f, 1f)] float chance = 1f;
        [Tooltip("落とす数の範囲（少ない数、多い数）")]
        [SerializeField] Vector2Int count = Vector2Int.one;

        public ItemData Item => item;

        /// <summary>今回落とす数を決める。落とさないときは 0</summary>
        public int Roll()
        {
            return UnityEngine.Random.value < chance ? UnityEngine.Random.Range(count.x, count.y + 1) : 0;
        }
    }
}
