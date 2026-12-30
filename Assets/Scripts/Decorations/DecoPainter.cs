using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace FrameBlast.Decorations
{
    /// <summary>写真の絵の上に、フレーム・スタンプ・ペンの線を描いて、1 枚の絵にする</summary>
    public class DecoPainter : IDisposable
    {
        /// <summary>デコした絵の横 ÷ 縦。手札のカードや飛ぶ写真の紙と同じにして、ふちが切れないようにする</summary>
        public const float Aspect = 1.5f;

        const int PicturePass = 0;
        const int StrokePass = 1;
        const int FramePass = 2;

        /// <summary>ペンの線に付ける、白いふちの太さ（線の太さに対する割合）</summary>
        const float StrokeOutline = 0.45f;

        static readonly int PictureId = Shader.PropertyToID("_Picture");
        static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        static readonly int PatternColorId = Shader.PropertyToID("_PatternColor");
        static readonly int FrameShapeId = Shader.PropertyToID("_FrameShape");

        readonly DecoSet set;
        readonly Material material;

        public DecoPainter(DecoSet set, Shader shader)
        {
            this.set = set;
            material = CoreUtils.CreateEngineMaterial(shader);
        }

        public void Dispose() => CoreUtils.Destroy(material);

        /// <summary>source の真ん中を target に写して、その上に decoration を描く</summary>
        public void Paint(Texture source, PhotoDecoration decoration, RenderTexture target)
        {
            CopyCenter(source, target);
            RenderTexture previous = RenderTexture.active;
            Graphics.SetRenderTarget(target);
            DrawFrame(decoration.frame);
            foreach (DecoMark mark in decoration.marks)
            {
                if (mark.IsStroke) DrawStroke(mark);
                else DrawStamp(mark);
            }
            RenderTexture.active = previous;
            if (target.useMipMap && !target.autoGenerateMips) target.GenerateMips();
        }

        /// <summary>つぶれないように、target と同じ比率の真ん中だけを写す</summary>
        static void CopyCenter(Texture source, RenderTexture target)
        {
            float ratio = (float)source.width / source.height / ((float)target.width / target.height);
            Vector2 scale = ratio > 1f ? new Vector2(1f / ratio, 1f) : new Vector2(1f, ratio);
            Graphics.Blit(source, target, scale, (Vector2.one - scale) * 0.5f);
        }

        void DrawFrame(DecoFrame frame)
        {
            if (frame.IsNone) return;
            if (frame.IsImage)
            {
                DrawPicture(set.FindFrame(frame.image), new Vector2(0.5f, 0.5f), new Vector2(Aspect, 1f), 0f, false);
                return;
            }

            // 柄が見つからなければ、無地にする
            Texture2D pattern = set.FindPattern(frame.pattern);
            float width = set.FrameWidth(frame.width);
            material.SetTexture(PictureId, pattern != null ? pattern : Texture2D.blackTexture);
            material.SetColor(BaseColorId, set.ColorAt(frame.baseColor));
            material.SetColor(PatternColorId, set.ColorAt(frame.patternColor));
            material.SetVector(FrameShapeId, new Vector4(width, frame.round * 0.3f, frame.edge == DecoEdge.Wave ? 1f : 0f, Aspect));
            material.SetPass(FramePass);
            GL.Begin(GL.QUADS);
            Quad(new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(0f, 1f));
            GL.End();

            Texture2D corner = string.IsNullOrEmpty(frame.corner) ? null : set.FindStamp(frame.corner);
            if (corner == null) return;
            float inset = Mathf.Max(width * 0.75f, set.CornerSize * 0.42f);
            Vector2 near = new Vector2(inset / Aspect, inset);
            for (int i = 0; i < 4; i++)
            {
                bool right = i % 2 == 1, top = i >= 2;
                Vector2 position = new Vector2(right ? 1f - near.x : near.x, top ? 1f - near.y : near.y);
                DrawPicture(corner, position, Fit(corner, set.CornerSize), right == top ? -14f : 14f, right);
            }
        }

        void DrawStamp(DecoMark mark)
        {
            Texture2D texture = set.FindStamp(mark.stamp);
            DrawPicture(texture, mark.position, Fit(texture, mark.size), mark.angle, mark.flipped);
        }

        /// <summary>長いほうの辺が size になる、幅と高さ</summary>
        public static Vector2 Fit(Texture texture, float size)
        {
            if (texture == null) return Vector2.zero;
            float longest = Mathf.Max(texture.width, texture.height);
            return new Vector2(texture.width, texture.height) * (size / longest);
        }

        void DrawPicture(Texture texture, Vector2 center, Vector2 size, float angle, bool flipped)
        {
            if (texture == null) return;
            material.SetTexture(PictureId, texture);
            material.SetPass(PicturePass);
            Quaternion turn = Quaternion.Euler(0f, 0f, angle);
            Vector2 right = turn * new Vector3(size.x * 0.5f, 0f), up = turn * new Vector3(0f, size.y * 0.5f);
            if (flipped) right = -right;
            GL.Begin(GL.QUADS);
            Quad(ToPicture(center, -right - up), ToPicture(center, right - up), ToPicture(center, right + up), ToPicture(center, -right + up));
            GL.End();
        }

        void DrawStroke(DecoMark mark)
        {
            if (mark.points.Count == 0) return;
            DrawLine(mark.points, mark.width * (0.5f + StrokeOutline), Color.white);
            DrawLine(mark.points, mark.width * 0.5f, set.ColorAt(mark.color));
        }

        /// <summary>点をつないで、端とつなぎ目の丸い線を引く。1 点だけなら、丸を描く</summary>
        void DrawLine(List<Vector2> points, float radius, Color color)
        {
            material.SetColor(BaseColorId, color);
            material.SetPass(StrokePass);
            GL.Begin(GL.QUADS);
            for (int i = 0; i < Mathf.Max(1, points.Count - 1); i++)
            {
                Vector2 from = points[i], to = points[Mathf.Min(i + 1, points.Count - 1)];
                Vector2 along = new Vector2((to.x - from.x) * Aspect, to.y - from.y);
                float length = along.magnitude;
                along = length > 0.0001f ? along / length : Vector2.right;
                Vector2 side = new Vector2(-along.y, along.x);
                // なめらかなふちの分だけ、少し大きく描く
                float reach = radius * 1.1f + 0.004f;
                Corner(from, along, side, -reach, -reach, length, radius);
                Corner(from, along, side, length + reach, -reach, length, radius);
                Corner(from, along, side, length + reach, reach, length, radius);
                Corner(from, along, side, -reach, reach, length, radius);
            }
            GL.End();
        }

        static void Corner(Vector2 from, Vector2 along, Vector2 side, float x, float y, float length, float radius)
        {
            GL.MultiTexCoord3(0, x / radius, y / radius, length / radius);
            GL.Vertex(ToPicture(from, along * x + side * y));
        }

        /// <summary>center から、縦を 1 とした offset だけ離れた、写真の中の場所（0〜1）</summary>
        static Vector2 ToPicture(Vector2 center, Vector2 offset) => new Vector2(center.x + offset.x / Aspect, center.y + offset.y);

        static void Quad(Vector2 leftBottom, Vector2 rightBottom, Vector2 rightTop, Vector2 leftTop)
        {
            GL.MultiTexCoord3(0, 0f, 0f, 0f);
            GL.Vertex(leftBottom);
            GL.MultiTexCoord3(0, 1f, 0f, 0f);
            GL.Vertex(rightBottom);
            GL.MultiTexCoord3(0, 1f, 1f, 0f);
            GL.Vertex(rightTop);
            GL.MultiTexCoord3(0, 0f, 1f, 0f);
            GL.Vertex(leftTop);
        }
    }
}
