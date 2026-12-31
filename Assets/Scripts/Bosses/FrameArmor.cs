using System;
using FrameBlast.Abilities;
using FrameBlast.Audio;
using FrameBlast.Combat;
using FrameBlast.Effects;
using FrameBlast.Enemies;
using FrameBlast.Photography;
using UnityEngine;
using Random = UnityEngine.Random;

namespace FrameBlast.Bosses
{
    /// <summary>
    /// 【思い出の守り人】閉じ込めた 4 つの思い出（FrameSeal）を、順番にまとう。
    /// まとっている思い出に合うカメラの能力を使うと、一度で構えが崩れ、起き上がると次の思い出をまとう。
    /// ふつうに当てたダメージは、ほとんど通らない。
    /// </summary>
    [RequireComponent(typeof(PhotoSubject), typeof(ElementStatus), typeof(ElementAura))]
    [RequireComponent(typeof(GhostView), typeof(EnemyPhotoStop))]
    public class FrameArmor : BossArmor
    {
        static readonly int EmissiveColorId = Shader.PropertyToID("_EmissiveColor");

        /// <summary>まとう思い出が変わったとき（崩れている間は None）</summary>
        public static event Action<FrameSeal> SealChanged;

        [Header("思い出")]
        [Tooltip("まとう順番。最後まで行ったら、最初に戻る")]
        [SerializeField] FrameSeal[] order = { FrameSeal.Color, FrameSeal.Veil, FrameSeal.Motion, FrameSeal.Still };
        [Tooltip("思い出が割れて、倒れている時間（秒）")]
        [SerializeField, Min(0.1f)] float brokenTime = 7f;
        [Tooltip("起き上がってから、次の思い出をまとうまでの時間（秒）")]
        [SerializeField, Min(0f)] float wearDelay = 1.5f;
        [Tooltip("枠に付いた石。order と同じ順。まとっている間だけ光る")]
        [SerializeField] Renderer[] gems = new Renderer[0];
        [SerializeField, ColorUsage(false, true)] Color gemColor = new Color(6f, 3.4f, 0.9f);
        [SerializeField] OneShotEffect wearEffect;
        [SerializeField] SoundData wearSound;

        [Header("色")]
        [Tooltip("まとう属性。敵の属性が決まっている場所（MonsterElementField）では、その属性になる")]
        [SerializeField] Element[] elements = { Element.Fire, Element.Water, Element.Ice, Element.Thunder };

        [Header("姿を消す")]
        [SerializeField] Renderer[] bodies = new Renderer[0];
        [SerializeField] GameObject[] attachments = new GameObject[0];
        [Tooltip("撮られなければ、この時間で一度姿を現す（秒）")]
        [SerializeField, Min(0.1f)] float hiddenTime = 16f;
        [Tooltip("姿を現してから、また消えるまでの時間（秒）")]
        [SerializeField, Min(0.1f)] float visibleTime = 5f;
        [SerializeField] SoundData vanishSound;
        [SerializeField] SoundData appearSound;

        [Header("動きを移す")]
        [SerializeField] CameraAbilityData motionAbility;

        PhotoSubject subject;
        ElementStatus status;
        ElementAura aura;
        GhostView ghost;
        EnemyPhotoStop photoStop;
        EnemyAttack[] attacks;
        MaterialPropertyBlock block;
        int next;
        float wearTime = float.PositiveInfinity;
        float veilTime;

        /// <summary>今まとっている思い出。崩れている間は None</summary>
        public FrameSeal Seal { get; private set; }
        /// <summary>姿を消しているか</summary>
        public bool IsHidden { get; private set; }

        protected override bool IsWeakTo(in Hit hit) => false;

        protected override void Awake()
        {
            base.Awake();
            subject = GetComponent<PhotoSubject>();
            status = GetComponent<ElementStatus>();
            aura = GetComponent<ElementAura>();
            ghost = GetComponent<GhostView>();
            photoStop = GetComponent<EnemyPhotoStop>();
            attacks = GetComponents<EnemyAttack>();
            block = new MaterialPropertyBlock();
            LightGems();
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            Broken += OnBroken;
            Brain.StateChanged += OnStateChanged;
            Target.Reacted += OnReacted;
            Target.PhotoReceived += OnPhotoReceived;
            subject.Exposed += OnExposed;
            photoStop.Stopped += OnStopped;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            Broken -= OnBroken;
            Brain.StateChanged -= OnStateChanged;
            Target.Reacted -= OnReacted;
            Target.PhotoReceived -= OnPhotoReceived;
            subject.Exposed -= OnExposed;
            photoStop.Stopped -= OnStopped;
            // シーンが閉じるときは、エフェクトを出さない
            if (IsHidden && gameObject.scene.isLoaded) SetHidden(false);
        }

        protected override void Update()
        {
            base.Update();
            if (Seal == FrameSeal.None)
            {
                // 攻撃の途中ではまとわない
                if (Brain.State == EnemyState.Chase && !Brain.IsStopped && Time.time >= wearTime) Wear(order[next]);
                return;
            }
            if (Seal != FrameSeal.Veil) return;
            bool canHide = Brain.State == EnemyState.Chase || Brain.State == EnemyState.Attack;
            if (IsHidden && !canHide) SetHidden(false);
            else if (Brain.State == EnemyState.Chase && Time.time >= veilTime) SetHidden(!IsHidden);
        }

        void OnStateChanged(EnemyState state)
        {
            if (state == EnemyState.Dead) Wear(FrameSeal.None);
            else if (state == EnemyState.Chase && Seal == FrameSeal.None && float.IsPositiveInfinity(wearTime)) wearTime = Time.time + wearDelay;
        }

        void OnBroken()
        {
            if (Seal != FrameSeal.None) next = (next + 1) % order.Length;
            Wear(FrameSeal.None);
        }

        void Wear(FrameSeal seal)
        {
            if (IsHidden) SetHidden(false);
            bool changed = Seal != seal;
            Seal = seal;
            wearTime = float.PositiveInfinity;

            bool hasColor = seal == FrameSeal.Color;
            status.InnateElement = MonsterElementField.For(hasColor ? elements[Random.Range(0, elements.Length)] : Element.None);
            if (hasColor) aura.Show(status.InnateElement);
            else aura.Shatter();
            if (seal == FrameSeal.Veil) SetHidden(true);

            LightGems();
            if (!changed) return;
            if (seal != FrameSeal.None)
            {
                EffectPlayer.PlayAt(wearEffect, Brain.BodyBounds.center, Quaternion.identity);
                SoundPlayer.PlayAt(wearSound, transform.position);
            }
            SealChanged?.Invoke(seal);
        }

        void LightGems()
        {
            for (int i = 0; i < gems.Length; i++)
            {
                bool isLit = Seal != FrameSeal.None && i < order.Length && order[i] == Seal;
                gems[i].GetPropertyBlock(block);
                block.SetColor(EmissiveColorId, isLit ? gemColor : gemColor * 0.03f);
                gems[i].SetPropertyBlock(block);
            }
        }

        // ---- 思い出の割り方 ----

        void OnReacted(ElementReaction reaction) => BreakIf(FrameSeal.Color);

        void OnExposed(Photo photo)
        {
            if (IsHidden && ghost.Develops(photo)) BreakIf(FrameSeal.Veil);
        }

        void OnPhotoReceived(Photo photo, Hit hit)
        {
            if (photo.Motion == PhotoMotion.Spin && photo.Carries(motionAbility)) BreakIf(FrameSeal.Motion);
        }

        void OnStopped(float time)
        {
            if (Brain.State == EnemyState.Attack) BreakIf(FrameSeal.Still);
        }

        void BreakIf(FrameSeal seal)
        {
            if (Seal == seal && !IsDown && !Target.Health.IsDead) Break(brokenTime);
        }

        // ---- 姿を消す ----

        void SetHidden(bool hidden)
        {
            IsHidden = hidden;
            ghost.IsHidden = hidden;
            Target.IsConcealed = hidden;
            veilTime = Time.time + (hidden ? hiddenTime : visibleTime);
            foreach (Renderer body in bodies) if (body != null) body.enabled = !hidden;
            foreach (GameObject attachment in attachments) if (attachment != null) attachment.SetActive(!hidden);
            // 見えない相手に、よけようのない攻撃はさせない。光の玉だけにする
            foreach (EnemyAttack attack in attacks) attack.IsSuppressed = hidden && !(attack is EnemyShootAttack);
            SoundPlayer.PlayAt(hidden ? vanishSound : appearSound, transform.position);
        }
    }
}
