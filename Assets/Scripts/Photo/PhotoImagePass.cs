using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace FrameBlast.Photography
{
    /// <summary>
    /// 描き終わった画面を、写真の画像に写し取る処理（HDRP の Custom Pass）。
    /// 画面をもう一度描くのではなく、できあがった絵を写すだけなので軽い。照準や手札などの UI は写らない。
    /// </summary>
    class PhotoImagePass : CustomPass
    {
        /// <summary>透明度を「不透明」にそろえるマテリアル（FrameBlast/OpaqueAlpha）</summary>
        public Material OpaqueAlpha { get; set; }

        readonly List<(Camera camera, RenderTexture image)> requests = new List<(Camera, RenderTexture)>();

        public PhotoImagePass()
        {
            name = "Photo Image";
            enabled = false;
        }

        /// <summary>次に camera の画面を描き終わったとき、image に写す</summary>
        public void Request(Camera camera, RenderTexture image)
        {
            requests.Add((camera, image));
            enabled = true;
        }

        protected override void Execute(CustomPassContext ctx)
        {
            for (int i = requests.Count - 1; i >= 0; i--)
            {
                (Camera camera, RenderTexture image) = requests[i];
                if (camera != null && camera != ctx.hdCamera.camera) continue;

                requests.RemoveAt(i);
                if (camera == null || image == null) continue;

                RTHandle handle = RTHandles.Alloc(image);
                CustomPassUtils.Copy(ctx, ctx.cameraColorBuffer, handle);
                // 炎や水などを描いたところに残る透明度を消す（残すと、写真のその部分が透けて白く見える）
                if (OpaqueAlpha != null)
                {
                    CoreUtils.SetRenderTarget(ctx.cmd, handle);
                    ctx.cmd.DrawProcedural(Matrix4x4.identity, OpaqueAlpha, 0, MeshTopology.Triangles, 3);
                }
                // 小さく表示してもちらつかないように、縮小した画像も作っておく
                ctx.cmd.GenerateMips(image);
                handle.Release();
            }
            enabled = requests.Count > 0;
        }
    }
}
