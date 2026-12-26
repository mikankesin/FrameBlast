using System.Collections.Generic;
using FrameBlast.Audio;
using UnityEngine;

namespace FrameBlast.Combat
{
    /// <summary>攻撃を受けたときの音を鳴らす。CombatTarget と同じところに付ける</summary>
    [RequireComponent(typeof(CombatTarget))]
    public class HitSounds : MonoBehaviour
    {
        [SerializeField] HitSoundSet sounds;
        [Tooltip("コンボが重なったとき、次のコンボの音までずらす時間（秒）。同時に鳴らすと、音が割れて聞き分けられない")]
        [SerializeField, Min(0f)] float comboStep = 0.16f;

        CombatTarget target;
        ElementStatus status;

        void Awake()
        {
            target = GetComponent<CombatTarget>();
            status = GetComponent<ElementStatus>();
        }

        void OnEnable()
        {
            target.HitReceived += OnHit;
            target.ComboReceived += OnCombo;
            if (status != null) status.ConditionChanged += OnConditionChanged;
        }

        void OnDisable()
        {
            target.HitReceived -= OnHit;
            target.ComboReceived -= OnCombo;
            if (status != null) status.ConditionChanged -= OnConditionChanged;
        }

        void OnHit(Hit hit) => SoundPlayer.PlayAt(sounds.ForHit(hit.Element), target.AimPoint);

        void OnCombo(IReadOnlyList<ComboKind> combos)
        {
            for (int i = 0; i < combos.Count; i++) SoundPlayer.PlayAt(sounds.ForCombo(combos[i]), target.AimPoint, i * comboStep);
        }

        void OnConditionChanged(ElementCondition previous, ElementCondition next)
        {
            if (target.Health.IsDead) return;
            // 反応で消えたときの音は、反応の側で鳴らす
            bool thawed = status.TimedOut && (previous & ~next & ElementCondition.Frozen) != 0;
            if (thawed) SoundPlayer.PlayAt(sounds.Thawed, target.AimPoint);
        }
    }
}
