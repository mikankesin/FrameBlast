using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.CameraSkills
{
    /// <summary>スナップステップ。回避したすぐあとに撮ると、写りが良くなる。強さは、写りの良さが増える割合</summary>
    public class SnapStepSkill : CameraSkill
    {
        [Tooltip("回避してから、効いている時間（秒）")]
        [SerializeField, Min(0.1f)] float window = 1.8f;

        float dodgedTime = float.NegativeInfinity;

        bool IsActive => Time.time - dodgedTime <= window;

        public override float QualityScale => IsActive ? 1f + Strength : 1f;

        public override string FinderNote(PhotoPreview preview) => IsActive ? "スナップ" : null;

        protected override void OnEquip() => Owner.Movement.Dodged += OnDodged;

        void OnDestroy()
        {
            if (Owner != null) Owner.Movement.Dodged -= OnDodged;
        }

        void OnDodged() => dodgedTime = Time.time;
    }
}
