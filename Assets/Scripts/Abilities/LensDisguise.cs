using FrameBlast.Audio;
using FrameBlast.Combat;
using FrameBlast.Effects;
using FrameBlast.Enemies;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Abilities
{
    /// <summary>
    /// 【見通しのレンズ】物のふりをして待ちぶせしている敵。「見通す」モードで構えると、正体がうっすら光って見える（GhostView）。
    /// その写真に写ると正体がばれて、ひっくり返る。ふりをしている間は、攻撃がほとんど効かない。
    /// </summary>
    [RequireComponent(typeof(EnemyBrain), typeof(EnemyAmbush), typeof(PhotoSubject))]
    [RequireComponent(typeof(GhostView))]
    public class LensDisguise : MonoBehaviour, IHitFilter
    {
        [Tooltip("ばれて、ひっくり返っている時間（秒）。写りの悪い写真のときと、良い写真のとき")]
        [SerializeField] Vector2 spottedTime = new Vector2(3.5f, 6f);
        [Tooltip("ふりをしている間に受けるダメージの倍率")]
        [SerializeField, Range(0f, 1f)] float disguisedDamageScale = 0.1f;
        [SerializeField] OneShotEffect spottedEffect;
        [SerializeField] SoundData spottedSound;

        EnemyBrain brain;
        PhotoSubject subject;
        GhostView ghost;

        bool IsDisguised => brain.State == EnemyState.Disguise;

        void Awake()
        {
            brain = GetComponent<EnemyBrain>();
            subject = GetComponent<PhotoSubject>();
            ghost = GetComponent<GhostView>();
        }

        void OnEnable() => subject.Exposed += OnExposed;

        void OnDisable() => subject.Exposed -= OnExposed;

        void Update() => ghost.IsHidden = IsDisguised;

        void OnExposed(Photo photo)
        {
            if (!IsDisguised || !ghost.Develops(photo)) return;
            brain.Topple(photo.AbilityTime(spottedTime));
            EffectPlayer.PlayAt(spottedEffect, brain.BodyBounds.center, Quaternion.identity);
            SoundPlayer.PlayAt(spottedSound, transform.position);
        }

        public Hit Filter(Hit hit) => IsDisguised ? hit.WithDamage(hit.Damage * disguisedDamageScale) : hit;
    }
}
