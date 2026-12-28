using FrameBlast.Audio;
using FrameBlast.Combat;
using FrameBlast.Effects;
using FrameBlast.Enemies;
using UnityEngine;

namespace FrameBlast.Bosses
{
    /// <summary>
    /// 【移り気な大スライム】時間がたつか、倒れて起き上がるたびに、まとう属性が変わる。体の色と、撃ってくる弾も変わる。
    /// まとっている属性とちがう属性を当てると反応して、構えが崩れる（ReactionArmor）。
    /// </summary>
    [RequireComponent(typeof(EnemyBrain), typeof(ReactionArmor), typeof(ElementStatus))]
    [RequireComponent(typeof(ElementAura))]
    public class ElementShift : MonoBehaviour
    {
        [Tooltip("変わっていく姿。始めは 1 つ目")]
        [SerializeField] ElementForm[] forms = new ElementForm[0];
        [SerializeField] Renderer body;
        [Tooltip("次の属性に変わるまでの時間の範囲（秒）")]
        [SerializeField] Vector2 shiftTime = new Vector2(14f, 18f);
        [Tooltip("段階が進んでからの、変わるまでの時間の範囲（秒）")]
        [SerializeField] Vector2 fastShiftTime = new Vector2(8f, 11f);

        [Header("演出")]
        [SerializeField] OneShotEffect shiftEffect;
        [SerializeField, Min(0f)] float effectScale = 2f;
        [SerializeField] SoundData shiftSound;

        EnemyBrain brain;
        ReactionArmor armor;
        ElementStatus status;
        ElementAura aura;
        BossPhases phases;
        int current;
        float nextTime = float.PositiveInfinity;
        bool isFast;
        bool isBroken;

        /// <summary>今まとっている属性。崩れている間は None</summary>
        public Element Element => status.InnateElement;

        void Awake()
        {
            brain = GetComponent<EnemyBrain>();
            armor = GetComponent<ReactionArmor>();
            status = GetComponent<ElementStatus>();
            aura = GetComponent<ElementAura>();
            phases = GetComponent<BossPhases>();
        }

        void OnEnable()
        {
            armor.Broken += OnBroken;
            brain.StateChanged += OnStateChanged;
            if (phases != null) phases.Advanced += OnAdvanced;
        }

        void OnDisable()
        {
            armor.Broken -= OnBroken;
            brain.StateChanged -= OnStateChanged;
            if (phases != null) phases.Advanced -= OnAdvanced;
        }

        void Start() => Wear(0);

        void OnAdvanced(int phase)
        {
            isFast = true;
            nextTime = Time.time;
        }

        void Update()
        {
            // 攻撃の途中では変わらない（溜めた弾と、色がずれないように）
            if (brain.enabled && !brain.IsStopped && brain.State == EnemyState.Chase && Time.time >= nextTime) Shift();
        }

        void OnBroken()
        {
            isBroken = true;
            status.InnateElement = Element.None;
            aura.Shatter();
        }

        void OnStateChanged(EnemyState state)
        {
            if (state != EnemyState.Chase) return;
            if (isBroken) Shift();
            else if (float.IsPositiveInfinity(nextTime)) SetTimer();
        }

        /// <summary>今とちがう属性に変わる</summary>
        void Shift()
        {
            Wear((current + Random.Range(1, forms.Length)) % forms.Length);
            SetTimer();
            EffectPlayer.PlayAt(shiftEffect, brain.BodyBounds.center, Quaternion.identity, effectScale, ElementColors.For(Element));
            SoundPlayer.PlayAt(shiftSound, transform.position);
        }

        void SetTimer()
        {
            Vector2 range = isFast ? fastShiftTime : shiftTime;
            nextTime = Time.time + Random.Range(range.x, range.y);
        }

        void Wear(int index)
        {
            current = index;
            isBroken = false;
            ElementForm form = forms[index];
            status.InnateElement = form.element;
            body.sharedMaterial = form.body;
            aura.Show(form.element);
            foreach (ElementForm other in forms)
                foreach (EnemyAttack attack in other.attacks) attack.IsSuppressed = other != form;
        }
    }
}
