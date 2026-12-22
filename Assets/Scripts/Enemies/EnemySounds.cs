using FrameBlast.Audio;
using FrameBlast.Combat;
using UnityEngine;

namespace FrameBlast.Enemies
{
    /// <summary>敵の状態に合わせて音を鳴らす</summary>
    [RequireComponent(typeof(EnemyBrain), typeof(EnemyMotor), typeof(CombatTarget))]
    public class EnemySounds : MonoBehaviour
    {
        [SerializeField] EnemySoundData sounds;

        EnemyBrain brain;
        EnemyMotor motor;
        CombatTarget target;
        float moved;

        void Awake()
        {
            brain = GetComponent<EnemyBrain>();
            motor = GetComponent<EnemyMotor>();
            target = GetComponent<CombatTarget>();
        }

        void OnEnable()
        {
            brain.StateChanged += OnStateChanged;
            target.HitReceived += OnHit;
        }

        void OnDisable()
        {
            brain.StateChanged -= OnStateChanged;
            target.HitReceived -= OnHit;
        }

        void OnStateChanged(EnemyState state)
        {
            switch (state)
            {
                case EnemyState.Notice: Play(sounds.Notice); break;
                case EnemyState.Flinch: Play(sounds.Flinch); break;
                case EnemyState.Guard: Play(sounds.Guard); break;
                case EnemyState.Dead: Play(sounds.Death); break;
            }
        }

        void OnHit(Hit hit)
        {
            if (brain.State == EnemyState.Guard) Play(sounds.GuardHit);
        }

        void Update()
        {
            if (!motor.isActiveAndEnabled || brain.State == EnemyState.Dead || brain.State == EnemyState.Captured) return;
            moved += motor.Speed * Time.deltaTime;
            if (moved < sounds.MoveInterval) return;
            moved = 0f;
            Play(sounds.Move);
        }

        void Play(SoundData sound) => SoundPlayer.PlayAt(sound, transform.position);
    }
}
