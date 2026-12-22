using FrameBlast.Combat;
using UnityEngine;

namespace FrameBlast.Skills
{
    /// <summary>技の光を、属性の色に染める</summary>
    public static class ElementTint
    {
        static readonly int ColorId = Shader.PropertyToID("_Color");
        static MaterialPropertyBlock block;

        /// <summary>intensity は濃さ（0 で見えなくなる）</summary>
        public static void Apply(Renderer[] renderers, Element element, float brightness, float intensity)
        {
            block ??= new MaterialPropertyBlock();
            Color color = ElementColors.For(element) * (brightness * intensity);
            color.a = intensity;
            foreach (Renderer r in renderers)
            {
                if (r == null) continue;
                r.GetPropertyBlock(block);
                block.SetColor(ColorId, color);
                r.SetPropertyBlock(block);
            }
        }
    }
}
