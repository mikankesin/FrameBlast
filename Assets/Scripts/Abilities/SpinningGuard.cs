using FrameBlast.Audio;
using FrameBlast.Combat;
using FrameBlast.Effects;
using UnityEngine;

namespace FrameBlast.Abilities
{
    /// <summary>
    /// 体のまわりを速く回って、攻撃を弾く石の板。撮って止めると、板も止まって開き、その間だけ攻撃が通る。
    /// </summary>
    [RequireComponent(typeof(CombatTarget), typeof(EnemyPhotoStop))]
    public class SpinningGuard : MonoBehaviour, IHitFilter
    {
        [Tooltip("回す板をまとめたもの")]
        [SerializeField] Transform ring;
        [Tooltip("回る速さ（度/秒）")]
        [SerializeField] float spinSpeed = 260f;
        [Tooltip("回っている間に受けるダメージの倍率")]
        [SerializeField, Range(0f, 1f)] float damageScale = 0.1f;
        [Tooltip("止まっている間の、板の広がり")]
        [SerializeField, Min(1f)] float openScale = 1.45f;
        [Tooltip("止まっている間に、板が下がる距離（m）")]
        [SerializeField, Min(0f)] float openDrop = 0.45f;
        [Tooltip("開く・閉じるのにかかる時間（秒）")]
        [SerializeField, Min(0.01f)] float openTime = 0.25f;
        [SerializeField] OneShotEffect blockEffect;
        [SerializeField] SoundData blockSound;

        CombatTarget target;
        EnemyPhotoStop stop;
        Vector3 closedPosition;
        float opened;

        void Awake()
        {
            target = GetComponent<CombatTarget>();
            stop = GetComponent<EnemyPhotoStop>();
            closedPosition = ring.localPosition;
        }

        void Update()
        {
            if (target.Health.IsDead)
            {
                ring.gameObject.SetActive(false);
                return;
            }
            opened = Mathf.MoveTowards(opened, stop.IsActive ? 1f : 0f, Time.deltaTime / openTime);
            ring.localScale = Vector3.one * Mathf.Lerp(1f, openScale, opened);
            ring.localPosition = closedPosition + Vector3.down * (openDrop * opened);
            if (!stop.IsActive) ring.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.Self);
        }

        public Hit Filter(Hit hit)
        {
            if (stop.IsActive) return hit;
            Vector3 point = hit.Point != Vector3.zero ? hit.Point : target.AimPoint;
            Vector3 back = hit.Direction.sqrMagnitude > 0.01f ? -hit.Direction : transform.forward;
            EffectPlayer.PlayAt(blockEffect, point, Quaternion.LookRotation(back));
            SoundPlayer.PlayAt(blockSound, point);
            return hit.WithDamage(hit.Damage * damageScale);
        }
    }
}
