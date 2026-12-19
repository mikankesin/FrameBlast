using System;
using FrameBlast.Combat;
using FrameBlast.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FrameBlast.Photography
{
    /// <summary>
    /// 写真を撃つ。構えていないときに Fire を押すと、手札で選んでいる写真を使う。
    /// ・モンスターの写真：狙った相手に、写真を撮った方向（前後左右・上下）から攻撃が飛んでくる
    /// ・攻撃の写真：写っていた攻撃をコピーして、狙った方向へ撃つ
    /// ・環境の写真：写っていたものの属性を、狙った方向へ撃つ
    /// 狙いは画面の中央。中央の近くに相手がいれば、その相手を狙う（狙いの補助）。
    /// 撃った写真は手札からなくなる。
    /// </summary>
    [RequireComponent(typeof(PlayerAim))]
    public class PhotoLauncher : MonoBehaviour
    {
        [Header("入力")]
        [Tooltip("InputSystem_Actions の Player/Attack（撃つ）")]
        [SerializeField] InputActionReference fireAction;
        [Tooltip("InputSystem_Actions の Player/Previous（前の写真を選ぶ）")]
        [SerializeField] InputActionReference previousAction;
        [Tooltip("InputSystem_Actions の Player/Next（次の写真を選ぶ）")]
        [SerializeField] InputActionReference nextAction;

        [Header("参照")]
        [Tooltip("手札")]
        [SerializeField] PhotoAlbum album;
        [Tooltip("狙いを決める画面のカメラ。空なら Camera.main")]
        [SerializeField] Camera viewCamera;
        [Tooltip("弾が出る位置（プレイヤーの胸のあたり）")]
        [SerializeField] Transform muzzle;
        [Tooltip("写真の弾（攻撃の写真でコピーする弾が決まっていないときも、これを使う）")]
        [SerializeField] Projectile photoProjectile;

        [Header("狙い")]
        [Tooltip("狙える距離（m）")]
        [SerializeField, Min(1f)] float aimRange = 60f;
        [Tooltip("画面の中央からこの角度（度）の中にいる相手は、狙ったことにする")]
        [SerializeField, Range(0f, 20f)] float aimAssistAngle = 6f;
        [Tooltip("狙いの線が当たるレイヤー")]
        [SerializeField] LayerMask aimMask = ~0;

        [Header("撃つ")]
        [Tooltip("次に撃てるまでの時間（秒）")]
        [SerializeField, Min(0f)] float fireCooldown = 0.3f;
        [Tooltip("モンスターの写真の攻撃が、相手からどれだけ離れたところから飛んでくるか（m）")]
        [SerializeField, Min(0.5f)] float strikeDistance = 4f;
        [Tooltip("上から（俯瞰）の写真の攻撃が、どれだけ上から飛んでくるか（m）")]
        [SerializeField, Min(0f)] float strikeHeight = 3f;
        [Tooltip("環境の写真の威力の倍率。属性を与えるのが主なので、ダメージは小さめにする")]
        [SerializeField, Min(0f)] float environmentDamageScale = 0.2f;

        [Header("開発用")]
        [SerializeField] bool logShots = true;

        PlayerAim aim;
        float lastFireTime = float.NegativeInfinity;

        /// <summary>写真を撃ったとき</summary>
        public event Action<Photo> PhotoFired;

        void Awake()
        {
            aim = GetComponent<PlayerAim>();
        }

        void OnEnable()
        {
            if (fireAction != null) fireAction.action.Enable();
            if (previousAction != null) previousAction.action.Enable();
            if (nextAction != null) nextAction.action.Enable();
        }

        void Update()
        {
            if (album == null) return;

            if (previousAction != null && previousAction.action.WasPressedThisFrame()) album.SelectOffset(-1);
            if (nextAction != null && nextAction.action.WasPressedThisFrame()) album.SelectOffset(1);

            if (fireAction == null || !fireAction.action.WasPressedThisFrame()) return;
            if (aim.IsAiming || Cursor.lockState != CursorLockMode.Locked) return;
            if (Time.time - lastFireTime < fireCooldown) return;

            Photo photo = album.Selected;
            if (photo == null)
            {
                if (logShots) Debug.Log("[Fire] 撃てる写真がありません");
                return;
            }

            if (Fire(photo))
            {
                lastFireTime = Time.time;
                album.Remove(photo);
                PhotoFired?.Invoke(photo);
            }
        }

        /// <summary>写真を撃つ。撃てなかったら false（写真は手札に残る）</summary>
        bool Fire(Photo photo)
        {
            Camera cam = viewCamera != null ? viewCamera : Camera.main;
            if (cam == null || photoProjectile == null) return false;

            FindAim(cam, out Vector3 aimPoint, out CombatTarget target);
            float damage = photo.Subject.Power * (0.5f + photo.Quality);
            Vector3 origin = muzzle != null ? muzzle.position : transform.position + Vector3.up * 1.3f;

            switch (photo.Kind)
            {
                case SubjectKind.Monster:
                    if (target == null)
                    {
                        if (logShots) Debug.Log("[Fire] モンスターの写真は、相手を狙って撃ちます（画面の中央に相手を入れてください）");
                        return false;
                    }
                    Vector3 strikeOrigin = GetStrikeOrigin(target, photo);
                    Launch(photoProjectile, strikeOrigin, target.AimPoint - strikeOrigin, target, new Hit(damage, photo.Element, photo.Quality, Vector3.zero, gameObject));
                    break;

                case SubjectKind.Attack:
                    Projectile copied = photo.Subject.CopiedAttack != null ? photo.Subject.CopiedAttack : photoProjectile;
                    Launch(copied, origin, aimPoint - origin, target, new Hit(damage, photo.Element, photo.Quality, Vector3.zero, gameObject));
                    break;

                default:
                    Launch(photoProjectile, origin, aimPoint - origin, target, new Hit(damage * environmentDamageScale, photo.Element, photo.Quality, Vector3.zero, gameObject));
                    break;
            }

            if (logShots)
                Debug.Log($"[Fire] {photo.Subject.DisplayName}（{photo.Kind}）を撃った → {(target != null ? target.name : "狙った場所")}");
            return true;
        }

        void Launch(Projectile prefab, Vector3 origin, Vector3 direction, CombatTarget target, Hit hit)
        {
            Projectile projectile = Instantiate(prefab, origin, Quaternion.LookRotation(direction));
            projectile.Launch(hit, direction, target, transform);
        }

        /// <summary>
        /// 画面の中央に向かう線で狙う場所を決める。
        /// 線が相手に当たればその相手を、当たらなくても中央の近くに相手がいればその相手を狙う。
        /// </summary>
        void FindAim(Camera cam, out Vector3 aimPoint, out CombatTarget target)
        {
            Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            aimPoint = ray.GetPoint(aimRange);
            target = null;

            RaycastHit[] hits = Physics.RaycastAll(ray, aimRange, aimMask, QueryTriggerInteraction.Ignore);
            float nearest = float.MaxValue;
            foreach (RaycastHit hit in hits)
            {
                if (hit.transform.IsChildOf(transform) || hit.distance >= nearest) continue;
                nearest = hit.distance;
                aimPoint = hit.point;
                target = hit.collider.GetComponentInParent<CombatTarget>();
            }
            if (target != null) return;

            float bestAngle = aimAssistAngle;
            foreach (CombatTarget candidate in CombatTarget.Active)
            {
                if (candidate.Health.IsDead) continue;
                Vector3 toCandidate = candidate.AimPoint - ray.origin;
                if (toCandidate.magnitude > aimRange) continue;
                float angle = Vector3.Angle(ray.direction, toCandidate);
                if (angle < bestAngle)
                {
                    bestAngle = angle;
                    target = candidate;
                }
            }
            if (target != null) aimPoint = target.AimPoint;
        }

        /// <summary>モンスターの写真を撮った方向に合わせて、攻撃が飛んでくる位置を決める</summary>
        Vector3 GetStrikeOrigin(CombatTarget target, Photo photo)
        {
            Transform t = target.transform;
            Vector3 side;
            switch (photo.Direction)
            {
                case ShotDirection.Back: side = -t.forward; break;
                case ShotDirection.Left: side = -t.right; break;
                case ShotDirection.Right: side = t.right; break;
                default: side = t.forward; break;
            }
            side.y = 0f;
            side = side.sqrMagnitude > 0f ? side.normalized : Vector3.forward;

            Bounds bounds = target.GetBounds();
            Vector3 origin = target.AimPoint + side * (strikeDistance + bounds.extents.magnitude * 0.5f);
            switch (photo.Elevation)
            {
                case ShotElevation.High: origin.y = bounds.max.y + strikeHeight; break;
                case ShotElevation.Low: origin.y = bounds.min.y + 0.3f; break;
            }
            return origin;
        }
    }
}
