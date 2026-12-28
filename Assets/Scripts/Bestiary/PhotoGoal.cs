using System;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Bestiary
{
    /// <summary>図鑑の条件 1 つ。どのモンスターをどう撮ればよいか</summary>
    [Serializable]
    public class PhotoGoal
    {
        [SerializeField] PhotoGoalKind kind;
        [Tooltip("写りの良さが、これ以上なら認める")]
        [SerializeField, Range(0f, 1f)] float minQuality = 0.3f;
        [Tooltip("撮る攻撃（種類が「攻撃を撮る」のときだけ使う）")]
        [SerializeField] SubjectData attack;

        public PhotoGoalKind Kind => kind;
        public float MinQuality => minQuality;
        public SubjectData Attack => attack;

        /// <summary>monster の条件として、この写り方で合っているか</summary>
        public bool IsMetBy(SubjectData monster, SubjectData subject, float quality, ShotDirection direction, ShotElevation elevation)
        {
            if (subject != (kind == PhotoGoalKind.Attack ? attack : monster) || quality < minQuality) return false;
            switch (kind)
            {
                case PhotoGoalKind.Front: return direction == ShotDirection.Front;
                case PhotoGoalKind.Back: return direction == ShotDirection.Back;
                case PhotoGoalKind.Side: return direction == ShotDirection.Left || direction == ShotDirection.Right;
                case PhotoGoalKind.Above: return elevation == ShotElevation.High;
                case PhotoGoalKind.Below: return elevation == ShotElevation.Low;
                default: return true;
            }
        }
    }
}
