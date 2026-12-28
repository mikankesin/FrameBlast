using FrameBlast.Audio;
using FrameBlast.Combat;
using FrameBlast.Effects;
using FrameBlast.Enemies;
using UnityEngine;

namespace FrameBlast.Abilities
{
    /// <summary>
    /// 硬い甲羅。ふだんは攻撃を弾く。回されたり、ぶつけられたりして倒れると（EnemyMotionTransfer）、腹が見えて攻撃が通る。
    /// 凍結・感電で動けない間や、コンボで転ばせたときも通る。
    /// </summary>
    [RequireComponent(typeof(CombatTarget), typeof(EnemyBrain))]
    public class HardShell : MonoBehaviour, IHitFilter
    {
        [Tooltip("ふだん受けるダメージの倍率")]
        [SerializeField, Range(0f, 1f)] float damageScale = 0.08f;
        [SerializeField] OneShotEffect blockEffect;
        [SerializeField] SoundData blockSound;

        CombatTarget target;
        EnemyBrain brain;

        /// <summary>腹が見えていて、攻撃が通るか</summary>
        public bool IsOpen => brain.State == EnemyState.Down || brain.State == EnemyState.Immobilized;

        void Awake()
        {
            target = GetComponent<CombatTarget>();
            brain = GetComponent<EnemyBrain>();
        }

        public Hit Filter(Hit hit)
        {
            if (IsOpen) return hit;
            Vector3 point = hit.Point != Vector3.zero ? hit.Point : target.AimPoint;
            Vector3 back = hit.Direction.sqrMagnitude > 0.01f ? -hit.Direction : transform.forward;
            EffectPlayer.PlayAt(blockEffect, point, Quaternion.LookRotation(back));
            SoundPlayer.PlayAt(blockSound, point);
            return hit.WithDamage(hit.Damage * damageScale);
        }
    }
}
