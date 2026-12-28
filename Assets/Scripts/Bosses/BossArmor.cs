using System;
using System.Collections.Generic;
using FrameBlast.Audio;
using FrameBlast.Combat;
using FrameBlast.Effects;
using FrameBlast.Enemies;
using UnityEngine;

namespace FrameBlast.Bosses
{
    /// <summary>
    /// ボスの守りの土台。ふだんは硬く、弱点に当てないとダメージがほとんど通らない。
    /// 弱点に当て続けて「構え」が崩れると、しばらく倒れて、どこに当てても効くようになる。
    /// 何が弱点かは、派生したクラスが決める。
    /// </summary>
    [RequireComponent(typeof(EnemyBrain), typeof(CombatTarget))]
    public abstract class BossArmor : MonoBehaviour, IHitFilter
    {
        [Header("守り")]
        [Tooltip("弱点ではないところに当たったときの、ダメージの倍率")]
        [SerializeField, Range(0f, 1f)] float armoredScale = 0.2f;
        [Tooltip("弱点に当たったときの、ダメージの倍率。構えの減り方は変わらない。倒れている間は、いつも全部通る")]
        [SerializeField, Range(0f, 1f)] float weakScale = 1f;
        [Tooltip("弾いたときに出すエフェクト")]
        [SerializeField] OneShotEffect blockEffect;
        [SerializeField] SoundData blockSound;

        [Header("構え")]
        [Tooltip("弱点に、合わせてこれだけのダメージを与えると、構えが崩れる")]
        [SerializeField, Min(1f)] float postureMax = 70f;
        [Tooltip("守りを割る写真（投げた岩など）を当てたときに、構えが減る割合")]
        [SerializeField, Range(0f, 1f)] float breakShare = 0.6f;
        [Tooltip("コンボの「転倒」で、構えが減る割合")]
        [SerializeField, Range(0f, 1f)] float toppleShare = 0.35f;
        [Tooltip("当てられていない間に、構えが戻る速さ（1 秒あたり）")]
        [SerializeField, Min(0f)] float recovery = 3f;
        [Tooltip("当てられてから、構えが戻り始めるまでの時間（秒）")]
        [SerializeField, Min(0f)] float recoveryDelay = 4f;
        [Tooltip("構えが崩れて倒れている時間（秒）")]
        [SerializeField, Min(0.1f)] float downTime = 6f;
        [Tooltip("構えが崩れたときに出すエフェクト")]
        [SerializeField] OneShotEffect breakEffect;
        [SerializeField] SoundData breakSound;

        float damageTaken;
        float recoverTime;
        CombatTarget target;

        protected EnemyBrain Brain { get; private set; }
        protected CombatTarget Target => target;

        /// <summary>構えの残り（1 で満タン、0 で崩れる）</summary>
        public float PostureRatio => IsDown ? 0f : 1f - Mathf.Clamp01(damageTaken / postureMax);
        /// <summary>構えが崩れて、倒れているか</summary>
        public bool IsDown => Brain.State == EnemyState.Down;

        /// <summary>構えが崩れたとき</summary>
        public event Action Broken;

        protected virtual void Awake()
        {
            Brain = GetComponent<EnemyBrain>();
            target = GetComponent<CombatTarget>();
        }

        protected virtual void OnEnable()
        {
            target.HitReceived += OnHit;
            target.ComboReceived += OnCombo;
        }

        protected virtual void OnDisable()
        {
            target.HitReceived -= OnHit;
            target.ComboReceived -= OnCombo;
        }

        protected virtual void Update()
        {
            if (Time.time >= recoverTime) damageTaken = Mathf.Max(0f, damageTaken - recovery * Time.deltaTime);
        }

        /// <summary>この攻撃が、弱点に当たったか</summary>
        protected abstract bool IsWeakTo(in Hit hit);

        public Hit Filter(Hit hit)
        {
            if (IsDown) return hit;
            if (hit.BreaksArmor)
            {
                Weaken(postureMax * breakShare);
                return hit;
            }
            if (IsWeakTo(hit))
            {
                Weaken(hit.Damage);
                return hit.WithDamage(hit.Damage * weakScale);
            }
            Vector3 point = hit.Point != Vector3.zero ? hit.Point : target.AimPoint;
            Vector3 back = hit.Direction.sqrMagnitude > 0.01f ? -hit.Direction : transform.forward;
            EffectPlayer.PlayAt(blockEffect, point, Quaternion.LookRotation(back));
            SoundPlayer.PlayAt(blockSound, point);
            return hit.WithDamage(hit.Damage * armoredScale);
        }

        void Weaken(float amount)
        {
            damageTaken += amount;
            recoverTime = Time.time + recoveryDelay;
        }

        // 倒れるのは、当たったあとの処理が全部済んでから
        void OnHit(Hit hit) => TryBreak();

        void OnCombo(IReadOnlyList<ComboKind> combos)
        {
            foreach (ComboKind combo in combos)
            {
                if (combo != ComboKind.Topple || IsDown) continue;
                Weaken(postureMax * toppleShare);
                TryBreak();
                return;
            }
        }

        void TryBreak()
        {
            if (IsDown || target.Health.IsDead || damageTaken < postureMax) return;
            Break(downTime);
        }

        /// <summary>構えを、share の割合だけ減らす。なくなれば倒れる（弱点に当てる以外の崩し方）</summary>
        protected void HitPosture(float share)
        {
            if (IsDown || target.Health.IsDead) return;
            Weaken(postureMax * share);
            TryBreak();
        }

        /// <summary>構えを崩して、time 秒だけ倒れさせる</summary>
        protected void Break(float time)
        {
            damageTaken = 0f;
            EffectPlayer.PlayAt(breakEffect, target.AimPoint, Quaternion.identity);
            SoundPlayer.PlayAt(breakSound, transform.position);
            Brain.Topple(time);
            Broken?.Invoke();
        }
    }
}
