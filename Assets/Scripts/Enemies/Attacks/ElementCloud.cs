using System;
using FrameBlast.Combat;
using UnityEngine;

namespace FrameBlast.Enemies
{
    /// <summary>属性と、その属性のときに出す雲の組</summary>
    [Serializable]
    public class ElementCloud
    {
        [SerializeField] Element element = Element.Fire;
        [SerializeField] LingeringCloud cloud;

        /// <summary>clouds の中から、element の雲を選ぶ。なければ先頭</summary>
        public static LingeringCloud Pick(ElementCloud[] clouds, Element element)
        {
            foreach (ElementCloud candidate in clouds) if (candidate.element == element) return candidate.cloud;
            return clouds[0].cloud;
        }
    }
}
