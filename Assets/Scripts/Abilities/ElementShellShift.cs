using FrameBlast.Audio;
using FrameBlast.Combat;
using FrameBlast.Effects;
using FrameBlast.Enemies;
using UnityEngine;

namespace FrameBlast.Abilities
{
    /// <summary>
    /// 【属性の反応】時間がたつと、まとう属性が変わる敵（色変わりカメレオン）。体の色と、撃ってくる弾も一緒に変わる。
    /// 変わる少し前に、まわりの結晶が次の色になって知らせる。殻（ElementShell）が割れたら、もう変わらない。
    /// </summary>
    [RequireComponent(typeof(EnemyBrain), typeof(ElementShell), typeof(ElementAura))]
    public class ElementShellShift : MonoBehaviour
    {
        [Tooltip("変わっていく姿。どれから始まるかは、1 体ごとに違う")]
        [SerializeField] ElementForm[] forms = new ElementForm[0];
        [SerializeField] Renderer body;
        [Tooltip("変える材質の番号")]
        [SerializeField, Min(0)] int bodySlot;
        [Tooltip("次の属性に変わるまでの時間の範囲（秒）")]
        [SerializeField] Vector2 shiftTime = new Vector2(8f, 12f);
        [Tooltip("変わる前に、結晶の色で知らせる時間（秒）")]
        [SerializeField, Min(0f)] float noticeTime = 1.2f;

        [Header("演出")]
        [SerializeField] OneShotEffect shiftEffect;
        [SerializeField, Min(0f)] float effectScale = 1f;
        [SerializeField] SoundData shiftSound;

        EnemyBrain brain;
        ElementShell shell;
        ElementAura aura;
        int current;
        int next = -1;
        float changeTime = float.PositiveInfinity;

        void Awake()
        {
            brain = GetComponent<EnemyBrain>();
            shell = GetComponent<ElementShell>();
            aura = GetComponent<ElementAura>();
        }

        void OnEnable() => brain.StateChanged += OnStateChanged;

        void OnDisable() => brain.StateChanged -= OnStateChanged;

        void Start()
        {
            Wear(Random.Range(0, forms.Length));
            // 敵の属性が決まっている場所（色をなくした最後のダンジョン）では、変わらない
            if (MonsterElementField.IsActive) enabled = false;
        }

        void OnStateChanged(EnemyState state)
        {
            // 戦いが始まってから数える
            if (state == EnemyState.Chase && float.IsPositiveInfinity(changeTime)) SetTimer();
        }

        void Update()
        {
            if (shell.IsBroken)
            {
                enabled = false;
                return;
            }
            if (brain.IsStopped || Time.time < changeTime) return;
            if (next < 0)
            {
                next = (current + Random.Range(1, forms.Length)) % forms.Length;
                aura.Show(forms[next].element);
                changeTime = Time.time + noticeTime;
                return;
            }
            // 攻撃の途中では変わらない（溜めた弾と、色がずれないように）
            if (brain.State == EnemyState.Attack) return;
            Wear(next);
            next = -1;
            SetTimer();
            EffectPlayer.PlayAt(shiftEffect, brain.BodyBounds.center, Quaternion.identity, effectScale, ElementColors.For(forms[current].element));
            SoundPlayer.PlayAt(shiftSound, transform.position);
        }

        void SetTimer() => changeTime = Time.time + Random.Range(shiftTime.x, shiftTime.y);

        void Wear(int index)
        {
            current = index;
            ElementForm form = forms[index];
            Material[] materials = body.sharedMaterials;
            materials[bodySlot] = form.body;
            body.sharedMaterials = materials;
            shell.Wear(form.element);
            foreach (ElementForm other in forms)
                foreach (EnemyAttack attack in other.attacks) attack.IsSuppressed = other != form;
        }
    }
}
