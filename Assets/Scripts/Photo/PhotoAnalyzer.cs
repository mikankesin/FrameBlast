using System.Collections.Generic;
using UnityEngine;

namespace FrameBlast.Photography
{
    /// <summary>
    /// 画面に何がどう写っているかを調べる計算。
    /// ・写りの良さ：画面に占める大きさ × 中央への近さ（ピントは使わない）
    /// ・狙いのずれ：何を狙って撮ったか（主役を決めるのに使う）
    /// ・部位：画面の中央にいちばん近い部位
    /// ・角度：被写体の向きから見て、どちら側・どの高さから撮ったか
    /// 状態を持たないので、どこからでも呼べる。
    /// </summary>
    public static class PhotoAnalyzer
    {
        /// <summary>コンボになる向きに寄せるときの、向きの真ん中からの幅（度）。ふつうは 45 度</summary>
        const float ComboHalfAngle = 60f;
        /// <summary>コンボになる部位を選ばれやすくする、中央からの距離の倍率</summary>
        const float ComboPartScale = 0.67f;
        /// <summary>部位の目印がない相手で、枠の上から・下からこの割合までを、頭・脚とみなす</summary>
        const float EndShare = 0.4f;

        static readonly Vector3[] corners = new Vector3[8];
        static readonly Vector3[] outlineDirections = CreateOutlineDirections();
        static readonly Vector3[] outline = new Vector3[outlineDirections.Length];
        static readonly Vector2 screenCenter = new Vector2(0.5f, 0.5f);

        /// <summary>画面の中央（0〜1）</summary>
        public static Vector2 ScreenCenter => screenCenter;

        /// <summary>
        /// 被写体が画面にどう写っているかを測る。
        /// 画面の外・小さすぎる・ほかの物にさえぎられている場合は false。
        /// </summary>
        public static bool TryMeasure(Camera camera, PhotoSubject subject, FramingSettings settings, out SubjectFraming framing)
        {
            framing = default;
            if (subject.Data == null || !subject.TryGetWorldBounds(out Bounds bounds)) return false;
            if (!TryGetScreenRect(camera, bounds, out Rect rect)) return false;

            float fraction = rect.width * rect.height;
            if (fraction < settings.minScreenFraction) return false;
            if (IsOccluded(camera.transform.position, subject, bounds, settings.occlusionMask)) return false;

            float centerDistance = Vector2.Distance(rect.center, screenCenter);
            float sizeScore = Mathf.Clamp01(fraction / settings.fullSizeScreenFraction);
            float centerScore = 1f - Mathf.Clamp01(centerDistance / 0.5f);
            float quality = sizeScore * Mathf.Lerp(1f, centerScore, settings.centerWeight);

            float margin = subject.Data.Kind == SubjectKind.Attack ? settings.attackAimMargin : settings.aimMargin;
            framing = new SubjectFraming(subject, rect, fraction, GetAimOffset(rect, margin), quality);
            return true;
        }

        /// <summary>
        /// 狙いのずれ。中心からの距離を、写っている大きさ（＋おまけの margin）で割る。
        /// 目の前の大きな敵を撮ったのに、奥の小さな敵が主役になるのを防ぐ。
        /// </summary>
        static float GetAimOffset(Rect rect, float margin)
        {
            Vector2 toCenter = rect.center - screenCenter;
            return new Vector2(
                toCenter.x / (rect.width * 0.5f + margin),
                toCenter.y / (rect.height * 0.5f + margin)).magnitude;
        }

        /// <summary>
        /// 写っている部位のうち、画面の中央にいちばん近いもの。combo とコンボになる部位は、少し離れていても選ぶ。
        /// 部位の目印がなければ、写っている枠（rect）のどの高さを狙っているかで決める。
        /// </summary>
        public static BodyPart FindCenteredPart(Camera camera, PhotoSubject subject, Rect rect, ComboAim combo = default)
        {
            BodyPart best = BodyPart.None;
            float bestDistance = float.MaxValue;
            foreach (PhotoSubjectPart part in subject.Parts)
            {
                if (part == null || !part.isActiveAndEnabled) continue;
                Vector3 viewport = camera.WorldToViewportPoint(part.transform.position);
                if (viewport.z <= 0f || viewport.x < 0f || viewport.x > 1f || viewport.y < 0f || viewport.y > 1f) continue;

                float distance = Vector2.Distance(viewport, screenCenter);
                if (combo.Wants(part.Part)) distance *= ComboPartScale;
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = part.Part;
                }
            }
            return subject.Parts.Count > 0 ? best : PartInRect(rect);
        }

        static BodyPart PartInRect(Rect rect)
        {
            if (!rect.Contains(screenCenter)) return BodyPart.None;
            float height = Mathf.InverseLerp(rect.yMin, rect.yMax, screenCenter.y);
            if (height >= 1f - EndShare) return BodyPart.Head;
            return height <= EndShare ? BodyPart.Legs : BodyPart.Body;
        }

        /// <summary>被写体の向きから見て、どちら側から撮ったか。combo とコンボになる向きには、少しずれていても寄せる</summary>
        public static ShotDirection GetDirection(Transform subject, Vector3 cameraPosition, ComboAim combo = default)
        {
            Vector3 local = subject.InverseTransformDirection(cameraPosition - subject.position);
            float angle = Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg;
            if (combo.TryFindDirection(angle, ComboHalfAngle, out ShotDirection wanted)) return wanted;
            if (Mathf.Abs(angle) <= 45f) return ShotDirection.Front;
            if (Mathf.Abs(angle) >= 135f) return ShotDirection.Back;
            return angle > 0f ? ShotDirection.Right : ShotDirection.Left;
        }

        /// <summary>被写体の中心から見て、どの高さから撮ったか</summary>
        public static ShotElevation GetElevation(Vector3 subjectCenter, Vector3 cameraPosition, FramingSettings settings)
        {
            Vector3 toCamera = cameraPosition - subjectCenter;
            if (toCamera.sqrMagnitude < 0.0001f) return ShotElevation.Level;

            float angle = Mathf.Asin(Mathf.Clamp(toCamera.normalized.y, -1f, 1f)) * Mathf.Rad2Deg;
            if (angle > settings.highAngle) return ShotElevation.High;
            if (angle < -settings.lowAngle) return ShotElevation.Low;
            return ShotElevation.Level;
        }

        /// <summary>
        /// 見た目の輪郭に近い、画面の範囲（0〜1）。ファインダーの枠を出すのに使う。
        /// 箱の角まで含めると、丸いモンスターでは枠が大きくなりすぎるので、箱に収まる楕円体で測る。
        /// さえぎる物は調べないので軽く、毎フレーム呼べる。
        /// </summary>
        public static bool TryGetOutlineRect(Camera camera, PhotoSubject subject, out Rect rect)
        {
            rect = default;
            if (!subject.TryGetWorldBounds(out Bounds bounds)) return false;
            for (int i = 0; i < outline.Length; i++)
            {
                outline[i] = bounds.center + Vector3.Scale(bounds.extents, outlineDirections[i]);
            }
            return TryProject(camera, outline, out rect);
        }

        /// <summary>球の表面に散らばった向き（軸・辺・角の 26 方向）</summary>
        static Vector3[] CreateOutlineDirections()
        {
            List<Vector3> directions = new List<Vector3>();
            for (int x = -1; x <= 1; x++)
            for (int y = -1; y <= 1; y++)
            for (int z = -1; z <= 1; z++)
            {
                if (x != 0 || y != 0 || z != 0) directions.Add(new Vector3(x, y, z).normalized);
            }
            return directions.ToArray();
        }

        /// <summary>範囲の 8 つの角を画面に写し、画面に入っている部分の四角形を求める</summary>
        static bool TryGetScreenRect(Camera camera, Bounds bounds, out Rect rect)
        {
            Vector3 min = bounds.min;
            Vector3 max = bounds.max;
            corners[0] = new Vector3(min.x, min.y, min.z);
            corners[1] = new Vector3(max.x, min.y, min.z);
            corners[2] = new Vector3(min.x, max.y, min.z);
            corners[3] = new Vector3(max.x, max.y, min.z);
            corners[4] = new Vector3(min.x, min.y, max.z);
            corners[5] = new Vector3(max.x, min.y, max.z);
            corners[6] = new Vector3(min.x, max.y, max.z);
            corners[7] = new Vector3(max.x, max.y, max.z);
            return TryProject(camera, corners, out rect);
        }

        /// <summary>点を画面に写し、画面に入っている部分の四角形を求める</summary>
        static bool TryProject(Camera camera, Vector3[] points, out Rect rect)
        {
            rect = default;
            float xMin = float.MaxValue, yMin = float.MaxValue, xMax = float.MinValue, yMax = float.MinValue;
            int inFront = 0;
            foreach (Vector3 point in points)
            {
                Vector3 viewport = camera.WorldToViewportPoint(point);
                if (viewport.z <= 0f) continue;
                inFront++;
                xMin = Mathf.Min(xMin, viewport.x);
                yMin = Mathf.Min(yMin, viewport.y);
                xMax = Mathf.Max(xMax, viewport.x);
                yMax = Mathf.Max(yMax, viewport.y);
            }
            if (inFront == 0) return false;

            xMin = Mathf.Clamp01(xMin);
            yMin = Mathf.Clamp01(yMin);
            xMax = Mathf.Clamp01(xMax);
            yMax = Mathf.Clamp01(yMax);
            if (xMax <= xMin || yMax <= yMin) return false;

            rect = Rect.MinMaxRect(xMin, yMin, xMax, yMax);
            return true;
        }

        /// <summary>
        /// カメラから被写体までの間を、ほかの物がさえぎっているか。
        /// 中心と上の端の 2 か所を調べ、どちらかが見えていれば見えているとみなす。
        /// </summary>
        static bool IsOccluded(Vector3 from, PhotoSubject subject, Bounds bounds, LayerMask mask)
        {
            Vector3 top = new Vector3(bounds.center.x, bounds.max.y - bounds.extents.y * 0.1f, bounds.center.z);
            return IsBlocked(from, bounds.center, subject, mask) && IsBlocked(from, top, subject, mask);
        }

        static bool IsBlocked(Vector3 from, Vector3 to, PhotoSubject subject, LayerMask mask)
        {
            if (!Physics.Linecast(from, to, out RaycastHit hit, mask, QueryTriggerInteraction.Ignore)) return false;
            return !subject.Owns(hit.collider);
        }
    }
}
