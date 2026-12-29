using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>ワールドの場所を画面の位置に直す。画面の外や後ろなら、いちばん近い画面の端に寄せる</summary>
    public static class ScreenPin
    {
        /// <param name="margin">画面の端から空ける幅と高さ（ピクセル）</param>
        /// <returns>寄せないで、そのまま画面に入っていれば true</returns>
        public static bool Place(Camera cam, Vector3 world, Vector2 margin, out Vector2 screen)
        {
            Vector3 point = cam.WorldToScreenPoint(world);
            Vector2 center = new Vector2(cam.pixelWidth, cam.pixelHeight) * 0.5f;
            Vector2 limit = center - margin;
            Vector2 offset = (Vector2)point - center;
            bool isBehind = point.z <= 0f;
            if (!isBehind && Mathf.Abs(offset.x) <= limit.x && Mathf.Abs(offset.y) <= limit.y)
            {
                screen = point;
                return true;
            }

            if (isBehind)
            {
                // 後ろのものは左右が逆に出る。振り向く側の、画面の横の端に出す
                offset = new Vector2(offset.x > 0f ? -limit.x : limit.x, 0f);
            }
            screen = center + new Vector2(Mathf.Clamp(offset.x, -limit.x, limit.x), Mathf.Clamp(offset.y, -limit.y, limit.y));
            return false;
        }
    }
}
