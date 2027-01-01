using System;
using FrameBlast.Audio;
using FrameBlast.Effects;
using UnityEngine;

namespace FrameBlast.Combat
{
    /// <summary>
    /// まっすぐ（狙う相手がいれば曲がりながら）飛んで、当たった相手に攻撃を渡す弾。
    /// 道すじ（IProjectilePath）を渡すと、それに沿って飛ぶ。
    /// 当たり判定は毎フレームの SphereCast で行うので、速くてもすり抜けない。
    /// </summary>
    public class Projectile : MonoBehaviour
    {
        [Tooltip("速さ（m/秒）")]
        [SerializeField, Min(0.1f)] float speed = 30f;
        [Tooltip("消えるまでの時間（秒）")]
        [SerializeField, Min(0.1f)] float lifetime = 3f;
        [Tooltip("当たり判定の半径（m）")]
        [SerializeField, Min(0.01f)] float radius = 0.2f;
        [Tooltip("狙う相手に向かって曲がる速さ（度/秒）")]
        [SerializeField, Min(0f)] float turnSpeed = 540f;
        [Tooltip("当たるレイヤー")]
        [SerializeField] LayerMask hitMask = ~0;
        [Tooltip("当たった場所に残す雲（胞子の玉など）。空なら何も残さない")]
        [SerializeField] LingeringCloud impactCloud;
        [Tooltip("当たった瞬間のエフェクト。空なら出さない")]
        [SerializeField] ImpactEffectSet impactEffects;
        [Tooltip("当たった瞬間のエフェクトの大きさの倍率")]
        [SerializeField, Min(0f)] float impactScale = 1f;
        [Tooltip("属性の色に染める見た目")]
        [SerializeField] Renderer[] tintRenderers = new Renderer[0];
        [Tooltip("引く尾。弾が消えても、尾は自然に消えるまで残る。空なら弾と一緒に消える")]
        [SerializeField] ShotTrail trail;

        [Header("音")]
        [Tooltip("撃ち出した音。空なら鳴らさない")]
        [SerializeField] SoundData launchSound;
        [Tooltip("地面や壁に当たった音。相手に当たった音は、当たった側（HitSounds）が鳴らす")]
        [SerializeField] SoundData wallSound;

        static readonly RaycastHit[] hits = new RaycastHit[32];
        static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        static readonly int EmissiveColorId = Shader.PropertyToID("_EmissiveColor");
        /// <summary>光る軌跡（FrameBlast/Energy）の色</summary>
        static readonly int EnergyColorId = Shader.PropertyToID("_Color");

        Hit hit;
        Vector3 direction;
        AimTarget homingTarget;
        Transform owner;
        bool firedByTarget;
        float age;
        float pauseLeft;
        bool launched;
        IProjectilePath path;

        /// <summary>相手に当たって、ダメージを渡す直前</summary>
        public event Action<CombatTarget> Striking;
        /// <summary>攻撃を受けるもの（敵・仕掛け）に当たったとき。攻撃を渡したあとに呼ぶ</summary>
        public event Action<IHittable, Hit> Landed;
        /// <summary>当たるか、時間がたつかして、消えるとき（消えた場所）</summary>
        public event Action<Vector3> Finished;

        /// <summary>撃ち出す。target があれば、その中心に向かって曲がる。route があれば、それに沿って飛ぶ</summary>
        public void Launch(Hit payload, Vector3 launchDirection, AimTarget target, Transform shooter, IProjectilePath route = null)
        {
            path = route;
            hit = payload;
            direction = launchDirection.sqrMagnitude > 0f ? launchDirection.normalized : transform.forward;
            homingTarget = target;
            owner = shooter;
            firedByTarget = shooter != null && shooter.GetComponentInParent<CombatTarget>() != null;
            launched = true;
            transform.rotation = Quaternion.LookRotation(direction);
            Tint(ElementColors.For(payload.Element));
            SoundPlayer.PlayAt(launchSound, transform.position);
        }

        /// <summary>空中で止まっている、残りの時間（秒）</summary>
        public float PauseLeft => pauseLeft;

        /// <summary>time 秒だけ、空中で止める。その間は当たらない。過ぎると、続きから飛ぶ</summary>
        public void PauseFor(float time) => pauseLeft = Mathf.Max(pauseLeft, time);

        void Update()
        {
            if (!launched) return;
            if (pauseLeft > 0f)
            {
                pauseLeft -= Time.deltaTime;
                return;
            }

            age += Time.deltaTime;
            if (age >= lifetime)
            {
                Remove();
                return;
            }

            if (path != null)
            {
                FollowPath();
                return;
            }

            if (homingTarget != null && homingTarget.isActiveAndEnabled)
            {
                Vector3 toTarget = homingTarget.AimPoint - transform.position;
                direction = Vector3.RotateTowards(direction, toTarget.normalized, turnSpeed * Mathf.Deg2Rad * Time.deltaTime, 0f);
            }

            Move(speed * Time.deltaTime, true, true);
        }

        void FollowPath()
        {
            Vector3 step = path.Advance(Time.deltaTime) - transform.position;
            if (!launched) return;
            float distance = step.magnitude;
            if (distance > 0.0001f) direction = step / distance;
            bool solid = path.IsSolid;
            bool hitsScenery = path.HitsScenery;
            // 終わりまで来ても当たらなかったら、あとはまっすぐ飛ぶ
            if (path.IsFinished) path = null;
            Move(distance, solid, hitsScenery);
        }

        /// <summary>今の向きに進む。solid なら、途中のものに当たる。hitsScenery でなければ、岩や木は通り抜ける</summary>
        void Move(float distance, bool solid, bool hitsScenery)
        {
            if (solid && TryFindHit(distance, hitsScenery, out RaycastHit found))
            {
                // 始めから重なっているときは、当たった場所が分からない
                if (found.distance > 0f) transform.position = found.point;
                OnImpact(found);
                return;
            }

            transform.position += direction * distance;
            transform.rotation = Quaternion.LookRotation(direction);
        }

        bool TryFindHit(float distance, bool hitsScenery, out RaycastHit nearest)
        {
            nearest = default;
            int count = Physics.SphereCastNonAlloc(transform.position, radius, direction, hits, distance, hitMask, QueryTriggerInteraction.Collide);
            float best = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                if (owner != null && hits[i].transform.IsChildOf(owner)) continue;
                if (!ShotSurface.Stops(hits[i].collider)) continue;
                // 止まっていた弾が動き出すとき、自分の盾には当たらない
                if (hits[i].collider.transform.IsChildOf(transform)) continue;
                // 止めた弾は、敵の弾だけを受け止める
                if (!firedByTarget && hits[i].collider.TryGetComponent(out ShotShield _)) continue;
                // 回り込んでいる写真は、敵と仕掛けにだけ当たる（途中の水面には落ちない）
                if (!hitsScenery && (hits[i].collider.isTrigger || hits[i].collider.GetComponentInParent<IHittable>() == null)) continue;
                if (hits[i].distance < best)
                {
                    best = hits[i].distance;
                    nearest = hits[i];
                }
            }
            return best < float.MaxValue;
        }

        void OnImpact(RaycastHit found)
        {
            IHittable target = found.collider.GetComponentInParent<IHittable>();
            // 敵の弾は、ほかの敵にはダメージを与えない
            bool friendly = firedByTarget && target is CombatTarget;
            if (target != null && !friendly)
            {
                if (target is CombatTarget enemy) Striking?.Invoke(enemy);
                Hit landed = hit.At(transform.position, direction);
                target.ReceiveHit(landed);
                Landed?.Invoke(target, landed);
                if (impactEffects != null) impactEffects.PlayHit(hit.Element, transform.position, direction, impactScale);
            }
            else
            {
                SoundPlayer.PlayAt(wallSound, transform.position);
                if (impactEffects != null) impactEffects.PlayWall(hit.Element, transform.position, found.normal, impactScale);
            }
            if (impactCloud != null)
                Instantiate(impactCloud, transform.position, Quaternion.identity).Release(hit, firedByTarget);
            Remove();
        }

        /// <summary>当てずに消す（手元に戻ったブーメランなど）</summary>
        public void Vanish() => Remove();

        void Remove()
        {
            if (!launched) return;
            launched = false;
            Finished?.Invoke(transform.position);
            if (trail != null) trail.Detach();
            Destroy(gameObject);
        }

        void Tint(Color color)
        {
            MaterialPropertyBlock block = new MaterialPropertyBlock();
            foreach (Renderer r in tintRenderers)
            {
                if (r == null) continue;
                r.GetPropertyBlock(block);
                block.SetColor(BaseColorId, color);
                block.SetColor(EmissiveColorId, color * 4f);
                block.SetColor(EnergyColorId, color);
                r.SetPropertyBlock(block);
            }
        }
    }
}
