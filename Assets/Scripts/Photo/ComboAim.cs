using System.Collections.Generic;
using UnityEngine;

namespace FrameBlast.Photography
{
    /// <summary>
    /// 手札で印を付けた写真と、あと 1 枚でコンボになる向きと部位。撮るときに、少しずれていてもそちらへ寄せる。
    /// もうそろっているコンボの分は、寄せない。
    /// </summary>
    public readonly struct ComboAim
    {
        readonly bool front, back, left, right;
        readonly BodyPart part;

        ComboAim(bool front, bool back, bool left, bool right, BodyPart part)
        {
            this.front = front;
            this.back = back;
            this.left = left;
            this.right = right;
            this.part = part;
        }

        public static ComboAim For(IReadOnlyList<Photo> marked)
        {
            bool front = false, back = false, left = false, right = false, head = false, legs = false;
            foreach (Photo photo in marked)
            {
                if (photo.Kind != SubjectKind.Monster) continue;
                front |= photo.Direction == ShotDirection.Front;
                back |= photo.Direction == ShotDirection.Back;
                left |= photo.Direction == ShotDirection.Left;
                right |= photo.Direction == ShotDirection.Right;
                head |= photo.Part == BodyPart.Head;
                legs |= photo.Part == BodyPart.Legs;
            }
            bool pressed = (front && back) || (left && right);
            BodyPart part = head == legs ? BodyPart.None : head ? BodyPart.Legs : BodyPart.Head;
            return new ComboAim(!pressed && back, !pressed && front, !pressed && right, !pressed && left, part);
        }

        public bool Wants(BodyPart candidate) => part != BodyPart.None && candidate == part;

        /// <summary>相手の正面を 0、右を 90 とした angle（度）が、ほしい向きの真ん中から halfAngle の中なら、その向き。2 つあれば近いほう</summary>
        public bool TryFindDirection(float angle, float halfAngle, out ShotDirection direction)
        {
            direction = default;
            float best = halfAngle;
            bool found = false;
            Try(front, 0f, ShotDirection.Front, angle, ref best, ref direction, ref found);
            Try(back, 180f, ShotDirection.Back, angle, ref best, ref direction, ref found);
            Try(left, -90f, ShotDirection.Left, angle, ref best, ref direction, ref found);
            Try(right, 90f, ShotDirection.Right, angle, ref best, ref direction, ref found);
            return found;
        }

        static void Try(bool wanted, float center, ShotDirection candidate, float angle, ref float best, ref ShotDirection direction, ref bool found)
        {
            float off = Mathf.Abs(Mathf.DeltaAngle(angle, center));
            if (!wanted || off > best) return;
            best = off;
            direction = candidate;
            found = true;
        }
    }
}
