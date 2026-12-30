using System;
using FrameBlast.Combat;
using UnityEngine;

namespace FrameBlast.Enemies
{
    /// <summary>属性と、その属性のときに使う弾の組</summary>
    [Serializable]
    public class ElementShot
    {
        [SerializeField] Element element = Element.Fire;
        [SerializeField] Projectile shot;

        /// <summary>shots の中から、element の弾を選ぶ。なければ fallback</summary>
        public static Projectile Pick(ElementShot[] shots, Element element, Projectile fallback)
        {
            foreach (ElementShot candidate in shots) if (candidate.element == element && candidate.shot != null) return candidate.shot;
            return fallback;
        }
    }
}
