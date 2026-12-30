using DG.Tweening;
using FrameBlast.Audio;
using FrameBlast.Effects;
using FrameBlast.Enemies;
using UnityEngine;

namespace FrameBlast.Bosses
{
    /// <summary>【思い出の守り人】倒されると、背中の枠が後ろへ倒れて砕ける</summary>
    [RequireComponent(typeof(EnemyBrain))]
    public class FrameFall : MonoBehaviour
    {
        [Tooltip("倒れるもの。原点を、床に着いているところに合わせておく")]
        [SerializeField] Transform frame;
        [Tooltip("倒れたあとの角度（度）")]
        [SerializeField] Vector3 fallAngles = new Vector3(-86f, 0f, 0f);
        [Tooltip("倒されてから、枠が倒れ始めるまでの時間（秒）")]
        [SerializeField, Min(0f)] float delay = 0.9f;
        [SerializeField, Min(0.05f)] float fallTime = 1.3f;
        [SerializeField] SoundData crackSound;
        [Tooltip("床に着いたときのエフェクト")]
        [SerializeField] OneShotEffect landEffect;
        [SerializeField, Min(0.1f)] float effectScale = 2f;
        [SerializeField] SoundData landSound;

        EnemyBrain brain;

        void Awake()
        {
            brain = GetComponent<EnemyBrain>();
        }

        void OnEnable() => brain.StateChanged += OnStateChanged;

        void OnDisable() => brain.StateChanged -= OnStateChanged;

        void OnStateChanged(EnemyState state)
        {
            if (state != EnemyState.Dead) return;
            SoundPlayer.PlayAt(crackSound, frame.position);
            frame.DOLocalRotateQuaternion(Quaternion.Euler(fallAngles), fallTime)
                .SetDelay(delay)
                .SetEase(Ease.InCubic)
                .OnComplete(Land)
                .SetLink(frame.gameObject);
        }

        void Land()
        {
            EffectPlayer.PlayAt(landEffect, frame.position - frame.forward * 0.5f + frame.up * 3f, Quaternion.identity, effectScale);
            SoundPlayer.PlayAt(landSound, frame.position);
        }
    }
}
