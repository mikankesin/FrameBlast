using FrameBlast.Combat;
using UnityEngine;

namespace FrameBlast.Bosses
{
    /// <summary>【移り気な大スライム】ふつうの攻撃はほとんど通らない。まとっている属性と反応させると、一度で構えが崩れる</summary>
    public class ReactionArmor : BossArmor
    {
        [Header("属性の反応")]
        [Tooltip("反応で崩れたときの、倒れている時間（秒）")]
        [SerializeField, Min(0.1f)] float reactionDownTime = 5.5f;

        protected override bool IsWeakTo(in Hit hit) => false;

        protected override void OnEnable()
        {
            base.OnEnable();
            Target.Reacted += OnReacted;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            Target.Reacted -= OnReacted;
        }

        void OnReacted(ElementReaction reaction)
        {
            if (!IsDown && !Target.Health.IsDead) Break(reactionDownTime);
        }
    }
}
