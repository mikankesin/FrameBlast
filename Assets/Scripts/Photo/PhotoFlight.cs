using System;
using FrameBlast.Combat;
using UnityEngine;

namespace FrameBlast.Photography
{
    /// <summary>撃った写真が、手元から弧を描いて飛ぶ道すじの作り方</summary>
    [Serializable]
    public class PhotoFlight
    {
        [Tooltip("飛ぶ速さ（m/秒）。近すぎる・遠すぎるときは、下の時間に収める")]
        [SerializeField, Min(1f)] float speed = 26f;
        [Tooltip("着くまでの時間の範囲（秒）")]
        [SerializeField] Vector2 timeRange = new Vector2(0.32f, 0.9f);
        [Tooltip("まとめて撃ったとき、1 枚ごとに着くのを遅らせる時間（秒）")]
        [SerializeField, Min(0f)] float stagger = 0.04f;

        [Header("狙った場所へ飛ぶとき")]
        [Tooltip("横にふくらむ大きさ（距離に対する割合）と、その最大（m）")]
        [SerializeField, Min(0f)] float throwSwing = 0.16f;
        [SerializeField, Min(0f)] float maxThrowSwing = 2f;

        [Header("相手に回り込むとき")]
        [Tooltip("横にふくらむ大きさ（距離に対する割合）と、その範囲（m）")]
        [SerializeField, Min(0f)] float strikeSwing = 0.45f;
        [SerializeField] Vector2 strikeSwingRange = new Vector2(2f, 6f);
        [Tooltip("上にふくらむ大きさ（m）")]
        [SerializeField, Min(0f)] float strikeLift = 1.2f;
        [Tooltip("道すじのここまでは、途中のものを通り抜ける（0〜1）。そこから先は、間にいる敵に当たる。岩や木は、着くまで通り抜ける")]
        [SerializeField, Range(0f, 1f)] float strikeSolidFrom = 0.65f;

        /// <summary>手元から、狙った場所（相手がいれば、その相手）へ、横に弧を描いて飛ぶ</summary>
        public PhotoPath CreateThrow(Vector3 start, Vector3 aimPoint, AimTarget target, int index)
        {
            Vector3 end = target != null ? target.AimPoint : aimPoint;
            Vector3 toEnd = end - start;
            float distance = toEnd.magnitude;
            Vector3 swing = RightOf(toEnd) * (SideOf(index) * Mathf.Min(distance * throwSwing, maxThrowSwing));
            Vector3 control1 = start + toEnd * 0.3f + swing + Vector3.up * swing.magnitude * 0.25f;
            Vector3 control2 = -toEnd * 0.3f + swing * 0.6f;
            return Create(target, start, control1, control2, end, index, 0f, true, false);
        }

        /// <summary>手元から、相手の strikeOrigin の側へ回り込んで、そちらから当たる</summary>
        public PhotoPath CreateStrike(Vector3 start, Vector3 strikeOrigin, AimTarget target, int index)
        {
            Vector3 end = target.AimPoint;
            Vector3 toEnd = end - start;
            float distance = toEnd.magnitude;
            Vector3 right = RightOf(toEnd);
            Vector3 approach = strikeOrigin - end;
            Vector3 flat = new Vector3(approach.x, 0f, approach.z).normalized;

            // 右や左から当てるときは、そちら側へふくらむ。前や後ろからのときは、1 枚ごとに左右に分ける
            float lean = Vector3.Dot(flat, right);
            float side = Mathf.Abs(lean) > 0.35f ? Mathf.Sign(lean) : SideOf(index);
            float width = Mathf.Clamp(distance * strikeSwing, strikeSwingRange.x, strikeSwingRange.y) * (1f + index / 2 * 0.15f);
            Vector3 swing = right * (side * width);
            // 向こう側から当てるときは、相手の体を横切らないように、横を通す
            float beyond = Mathf.Max(0f, Vector3.Dot(flat, new Vector3(toEnd.x, 0f, toEnd.z).normalized));

            Vector3 control1 = start + toEnd * 0.25f + swing + Vector3.up * (strikeLift * (1f + index % 3 * 0.3f));
            Vector3 control2 = approach * 1.4f + swing * (0.6f * beyond);
            return Create(target, start, control1, control2, end, index, strikeSolidFrom, false, true);
        }

        PhotoPath Create(AimTarget target, Vector3 start, Vector3 control1, Vector3 control2FromEnd, Vector3 end, int index, float solidFrom, bool hitsScenery, bool followsTurn)
        {
            float length = PhotoPath.EstimateLength(start, control1, end + control2FromEnd, end);
            float duration = Mathf.Clamp(length / speed, timeRange.x, timeRange.y) + index * stagger;
            return new PhotoPath(target, start, control1, control2FromEnd, end, duration, solidFrom, hitsScenery, followsTurn);
        }

        /// <summary>1 枚目は右手の側から。2 枚目からは左右交互</summary>
        static float SideOf(int index) => index % 2 == 0 ? 1f : -1f;

        static Vector3 RightOf(Vector3 direction)
        {
            Vector3 right = Vector3.Cross(Vector3.up, direction);
            return right.sqrMagnitude > 0.0001f ? right.normalized : Vector3.right;
        }
    }
}
