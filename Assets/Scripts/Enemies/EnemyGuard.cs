using FrameBlast.Combat;
using UnityEngine;

namespace FrameBlast.Enemies
{
    /// <summary>
    /// 守り（甲羅にこもるなど）。EnemyBrain が、ひるんだあとに始める。
    /// 守っている間は、受けるダメージが減り、ひるまない。転倒・凍結・感電と、守りを崩す反応（過熱爆発）で崩れる。
    /// </summary>
    public class EnemyGuard : MonoBehaviour, IHitFilter
    {
        [Header("アニメーション（Animator Controller の状態の名前）")]
        [SerializeField] string animationState = "Guard";
        [Tooltip("守っている間に攻撃を受けたとき")]
        [SerializeField] string hitAnimationState = "GuardHit";

        [Header("守り")]
        [Tooltip("守り続ける時間（秒）")]
        [SerializeField, Min(0.1f)] float duration = 2.5f;
        [Tooltip("守り終わってから、次に守れるまでの時間の範囲（秒）")]
        [SerializeField] Vector2 cooldown = new Vector2(5f, 8f);
        [Tooltip("守っている間に受けるダメージの倍率")]
        [SerializeField, Range(0f, 1f)] float damageScale = 0.2f;

        float readyTime;

        public string AnimationState => animationState;
        public string HitAnimationState => hitAnimationState;
        public float Duration => duration;
        /// <summary>守っているか</summary>
        public bool IsRaised { get; private set; }
        /// <summary>今、守り始められるか</summary>
        public bool CanRaise => isActiveAndEnabled && !IsRaised && Time.time >= readyTime;

        public void Raise()
        {
            IsRaised = true;
        }

        public void Lower()
        {
            if (!IsRaised) return;
            IsRaised = false;
            readyTime = Time.time + Random.Range(cooldown.x, cooldown.y);
        }

        public Hit Filter(Hit hit) => IsRaised ? hit.WithDamage(hit.Damage * damageScale) : hit;
    }
}
