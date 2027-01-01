using System;
using System.Collections.Generic;
using FrameBlast.Abilities;
using FrameBlast.Combat;
using FrameBlast.Equipment;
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
    /// 狙いは画面の中央。中央の近くに相手がいれば、その相手を狙う（狙いの補助）。敵のほかに、マップの仕掛けも狙える。
    /// 手札で印を付けた写真があれば、印の写真をまとめて撃つ。モンスターの写真の構図がそろうとコンボになる（PhotoComboRules）。
    /// FireAll を押すと、印に関係なく、手札の写真を全部まとめて撃つ。技の写真だけは残す。
    /// 技の写真を選んで撃つと、写っていたモンスターの技が出る（IPhotoTechnique）。仕掛けを狙っているときは、ふつうの写真として飛ばす。
    /// 撃った写真は手札からなくなり、写真の紙（PhotoPaper）が弧を描いて飛んでいく。攻撃の写真だけは、写っていた攻撃になって飛ぶ。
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
        [Tooltip("InputSystem_Actions の Player/Mark（選んでいる写真に、まとめて撃つ印を付ける・外す）")]
        [SerializeField] InputActionReference markAction;
        [Tooltip("InputSystem_Actions の Player/FireAll（手札の写真を全部まとめて撃つ）")]
        [SerializeField] InputActionReference fireAllAction;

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
        [Tooltip("モンスターの写真が、相手からどれだけ離れたところまで回り込むか（m）")]
        [SerializeField, Min(0.5f)] float strikeDistance = 4f;
        [Tooltip("上から（俯瞰）の写真が、どれだけ上まで回り込むか（m）")]
        [SerializeField, Min(0f)] float strikeHeight = 3f;
        [Tooltip("写りの良さによる、ダメージの倍率（いちばん悪いとき、いちばん良いとき）")]
        [SerializeField] Vector2 qualityDamageRange = new Vector2(0.5f, 1.5f);
        [Tooltip("環境の写真の威力の倍率。属性を与えるのが主なので、ダメージは小さめにする")]
        [SerializeField, Min(0f)] float environmentDamageScale = 0.2f;
        [Tooltip("まとめて撃つとき、弾が重ならないように出る位置をずらす距離（m）")]
        [SerializeField, Min(0f)] float volleySpread = 0.7f;

        [Tooltip("リターンフィルムで手札に戻ってきた写真の、威力の倍率")]
        [SerializeField, Range(0f, 1f)] float returnedDamageScale = 0.7f;

        [Header("飛び方")]
        [SerializeField] PhotoFlight flight = new PhotoFlight();

        [Header("コンボ")]
        [SerializeField] PhotoComboRules comboRules = new PhotoComboRules();
        [Tooltip("属性の決まり。3 色をまとめて撃ったときの技を決める")]
        [SerializeField] ElementRules elementRules;

        [Header("開発用")]
        [SerializeField] bool logShots = true;

        PlayerAim aim;
        PhotoModes modes;
        PlayerStats stats;
        IPhotoTechnique technique;
        IPhotoPassive passive;
        float lastFireTime = float.NegativeInfinity;
        readonly List<Photo> volley = new List<Photo>();
        readonly List<ComboKind> combos = new List<ComboKind>();
        readonly HashSet<Element> elements = new HashSet<Element>();
        /// <summary>紙になって飛んでいった写真。絵は、飛んでいる紙が持っている</summary>
        readonly HashSet<Photo> flying = new HashSet<Photo>();

        /// <summary>写真を撃ったとき（まとめて撃ったら 1 枚ずつ）</summary>
        public event Action<Photo> PhotoFired;
        /// <summary>1 回撃ったとき。まとめて撃った枚数を渡す</summary>
        public event Action<int> Fired;
        /// <summary>撃とうとしたが、撃てなかったとき（写真がない・狙う相手がいない）</summary>
        public event Action FireFailed;

        /// <summary>photos をまとめて撃ったらできるコンボを result に入れ、ダメージ倍率を返す（UI の予告用）</summary>
        public PhotoComboRules ComboRules => comboRules;

        public float PreviewCombos(IReadOnlyList<Photo> photos, List<ComboKind> result) => comboRules.Evaluate(photos, result);

        /// <summary>photos をまとめて撃ったら出る、3 色の技。色がそろっていなければ null</summary>
        public ElementReaction PreviewBlend(IReadOnlyList<Photo> photos)
        {
            elements.Clear();
            foreach (Photo photo in photos) elements.Add(photo.Element);
            return elementRules != null ? elementRules.FindBlend(elements) : null;
        }

        /// <summary>撃つ写真が入っている手札</summary>
        public PhotoAlbum Album => album;

        /// <summary>弾が出る位置</summary>
        public Transform Muzzle => muzzle != null ? muzzle : transform;
        public Vector3 MuzzlePosition => muzzle != null ? muzzle.position : transform.position + Vector3.up * 1.3f;

        /// <summary>今狙っている場所（ワールド座標）。中央の近くに相手がいれば、その中心</summary>
        public Vector3 GetAimPoint()
        {
            Camera cam = viewCamera != null ? viewCamera : Camera.main;
            if (cam == null) return MuzzlePosition + transform.forward * aimRange;
            FindAim(cam, out Vector3 aimPoint, out AimTarget target);
            return target != null ? target.AimPoint : aimPoint;
        }

        /// <summary>今狙っている相手。いなければ null</summary>
        public AimTarget FindTarget()
        {
            Camera cam = viewCamera != null ? viewCamera : Camera.main;
            if (cam == null) return null;
            FindAim(cam, out _, out AimTarget target);
            return target;
        }

        void Awake()
        {
            aim = GetComponent<PlayerAim>();
            modes = GetComponent<PhotoModes>();
            stats = GetComponent<PlayerStats>();
            technique = GetComponent<IPhotoTechnique>();
            passive = GetComponent<IPhotoPassive>();
        }

        void OnEnable()
        {
            if (fireAction != null) fireAction.action.Enable();
            if (previousAction != null) previousAction.action.Enable();
            if (nextAction != null) nextAction.action.Enable();
            if (markAction != null) markAction.action.Enable();
            if (fireAllAction != null) fireAllAction.action.Enable();
        }

        void Update()
        {
            if (album == null) return;

            // 構えている間のホイールは、写真のモードを選ぶのに使う
            if (modes == null || !modes.IsChoosing)
            {
                if (previousAction != null && previousAction.action.WasPressedThisFrame()) album.SelectOffset(-1);
                if (nextAction != null && nextAction.action.WasPressedThisFrame()) album.SelectOffset(1);
            }
            if (markAction != null && markAction.action.WasPressedThisFrame()) album.ToggleMarkSelected();

            bool fireAll = fireAllAction != null && fireAllAction.action.WasPressedThisFrame();
            bool fire = fireAction != null && fireAction.action.WasPressedThisFrame();
            if (!fireAll && !fire) return;
            if (aim.IsAiming || Cursor.lockState != CursorLockMode.Locked) return;
            if (Time.time - lastFireTime < fireCooldown) return;

            ChooseVolley(fireAll);
            if (volley.Count == 0)
            {
                if (logShots) Debug.Log("[Fire] 撃てる写真がありません");
                FireFailed?.Invoke();
                return;
            }

            if (!Fire(volley))
            {
                FireFailed?.Invoke();
                return;
            }

            lastFireTime = Time.time;
            foreach (Photo photo in volley)
            {
                if (flying.Contains(photo)) album.Take(photo);
                else album.Remove(photo);
                PhotoFired?.Invoke(photo);
            }
            Fired?.Invoke(volley.Count);
        }

        /// <summary>撃つ写真を volley に入れる。all なら、技の写真を除いた手札の全部。そうでなければ、選んでいる技の写真、印の写真があればその全部、なければ選んでいる 1 枚</summary>
        void ChooseVolley(bool all)
        {
            volley.Clear();
            if (all)
            {
                foreach (Photo photo in album.Photos) if (!photo.IsTechnique) volley.Add(photo);
            }
            else if (album.Selected != null && album.Selected.IsTechnique) volley.Add(album.Selected);
            else if (album.Marked.Count > 0) volley.AddRange(album.Marked);
            else if (album.Selected != null) volley.Add(album.Selected);
        }

        /// <summary>写真をまとめて撃つ。撃てなかったら false（写真は手札に残る）</summary>
        bool Fire(IReadOnlyList<Photo> photos)
        {
            Camera cam = viewCamera != null ? viewCamera : Camera.main;
            if (cam == null || photoProjectile == null) return false;

            FindAim(cam, out Vector3 aimPoint, out AimTarget target);

            flying.Clear();
            if (photos.Count == 1 && photos[0].IsTechnique && technique != null && (target == null || target is CombatTarget)) return technique.TryUse(photos[0]);

            bool hasMonster = false;
            foreach (Photo photo in photos) hasMonster |= photo.Kind == SubjectKind.Monster;
            if (hasMonster && target == null)
            {
                if (logShots) Debug.Log("[Fire] モンスターの写真は、相手を狙って撃ちます（画面の中央に相手を入れてください）");
                return false;
            }

            float comboMultiplier = comboRules.Evaluate(photos, combos);
            Action<CombatTarget> onStrike = combos.Count > 0 && target is CombatTarget enemy ? ComboOnFirstStrike(enemy) : null;
            Vector3 origin = MuzzlePosition;
            ElementReaction blended = PreviewBlend(photos);
            ElementBlend blend = blended != null ? new ElementBlend(blended) : null;
            float reactionScale = stats != null ? stats.Current.Multiplier(PlayerStat.ReactionDamage) : 1f;

            for (int i = 0; i < photos.Count; i++)
            {
                Photo photo = photos[i];
                float damage = DamageOf(photo);
                Vector3 spread = SpreadOffset(i);
                // 手元では、写真を束から配るくらいのずれにする
                Vector3 hand = origin + spread * 0.2f;
                Projectile projectile;
                Hit hit;

                switch (photo.Kind)
                {
                    case SubjectKind.Monster:
                        Vector3 strikeOrigin = GetStrikeOrigin(target, photo) + spread;
                        hit = new Hit(damage * comboMultiplier, photo.Element, photo.Potency, Vector3.zero, gameObject, comboMultiplier, reactionScale: reactionScale, blend: blend);
                        projectile = LaunchPhoto(photo, i, flight.CreateStrike(hand, strikeOrigin, target, i), hand, target.AimPoint - hand, target, hit, onStrike);
                        flying.Add(photo);
                        break;

                    case SubjectKind.Attack when photo.Subject.CopiedAttack != null:
                        hit = new Hit(damage, photo.Element, photo.Potency, Vector3.zero, gameObject, breaksArmor: photo.Subject.BreaksArmor, reactionScale: reactionScale, blend: blend);
                        projectile = Launch(photo, photo.Subject.CopiedAttack, origin + spread, aimPoint - origin, target, hit);
                        // 弾には絵が映らないので、当たるまで残しておいて、消えるときに消す
                        projectile.Finished += _ => photo.ReleaseImage();
                        flying.Add(photo);
                        break;

                    default:
                        float scale = photo.Kind == SubjectKind.Environment ? environmentDamageScale : 1f;
                        hit = new Hit(damage * scale, photo.Element, photo.Potency, Vector3.zero, gameObject, reactionScale: reactionScale, blend: blend);
                        projectile = LaunchPhoto(photo, i, flight.CreateThrow(hand, aimPoint, target, i), hand, aimPoint - hand, target, hit, null);
                        flying.Add(photo);
                        break;
                }
                passive?.OnLaunched(new PhotoShot(photo, projectile, target, hit, photos.Count == 1));

                if (logShots)
                    Debug.Log($"[Fire] {photo.Subject.DisplayName}（{photo.Kind}）を撃った → {(target != null ? target.name : "狙った場所")}");
            }

            if (combos.Count > 0)
            {
                if (logShots) Debug.Log($"[Fire] コンボ：{string.Join("・", combos.ConvertAll(PhotoLabels.ComboName))}（モンスターの写真のダメージ ×{comboMultiplier:0.##}）");
            }
            return true;
        }

        /// <summary>最初の 1 枚が target に当たった瞬間に、コンボを起こす（飛んでいる間に、先に転ばないように）</summary>
        Action<CombatTarget> ComboOnFirstStrike(CombatTarget target)
        {
            ComboKind[] kinds = combos.ToArray();
            bool done = false;
            return struck =>
            {
                if (done || struck != target) return;
                done = true;
                target.ReceiveCombo(kinds);
            };
        }

        /// <summary>まとめて撃つとき、i 枚目の弾の出る位置をずらす量。1 枚目はずらさない</summary>
        Vector3 SpreadOffset(int index)
        {
            if (index == 0) return Vector3.zero;
            float angle = index * 137.5f;
            return Quaternion.Euler(0f, angle, 0f) * Vector3.right * volleySpread + Vector3.up * (index % 2 == 0 ? 0.3f : -0.3f) * volleySpread;
        }

        /// <summary>photo を撃ったときの、写りの良さと装備を合わせた威力。コンボなどは含まない</summary>
        public float DamageOf(Photo photo)
        {
            float damage = photo.Subject.Power * photo.QualityScale(qualityDamageRange);
            if (stats != null) damage *= stats.Current.AttackMultiplier(photo.Element);
            if (photo.HasReturned) damage *= returnedDamageScale;
            return passive != null ? damage * passive.DamageScale(photo) : damage;
        }

        /// <summary>photo を 1 枚で撃ったときの、攻撃の中身。scale は威力にかける割合</summary>
        public Hit HitOf(Photo photo, float scale)
        {
            float reaction = stats != null ? stats.Current.Multiplier(PlayerStat.ReactionDamage) : 1f;
            return new Hit(DamageOf(photo) * scale, photo.Element, photo.Potency, Vector3.zero, gameObject, reactionScale: reaction);
        }

        /// <summary>photo の写しを、手札を減らさずに、origin から target へ飛ばす。index は何枚目か（1 枚ごとにずらす）</summary>
        public void LaunchCopy(Photo photo, Vector3 origin, AimTarget target, Hit hit, int index)
        {
            Vector3 start = origin + SpreadOffset(index) * 0.2f;
            LaunchPhoto(photo.Copy(), index, flight.CreateThrow(start, target.AimPoint, target, index), start, target.AimPoint - start, target, hit, null);
        }

        /// <summary>写真の紙を、path に沿って飛ばす。絵は、飛んでいる紙が持ち主になる</summary>
        Projectile LaunchPhoto(Photo photo, int index, PhotoPath path, Vector3 origin, Vector3 direction, AimTarget target, Hit hit, Action<CombatTarget> onStrike)
        {
            Projectile projectile = Instantiate(photoProjectile, origin, Quaternion.LookRotation(direction));
            if (onStrike != null) projectile.Striking += onStrike;
            HandOver(photo, projectile);
            projectile.Launch(hit, direction, target, transform, path);
            if (projectile.TryGetComponent(out PhotoPaper paper)) paper.Show(photo, index % 2 != 0);
            return projectile;
        }

        Projectile Launch(Photo photo, Projectile prefab, Vector3 origin, Vector3 direction, AimTarget target, Hit hit)
        {
            Projectile projectile = Instantiate(prefab, origin, Quaternion.LookRotation(direction));
            HandOver(photo, projectile);
            projectile.Launch(hit, direction, target, transform);
            return projectile;
        }

        /// <summary>当たった相手が写真の中身を見るもの（仕掛け）なら、写真を渡す</summary>
        static void HandOver(Photo photo, Projectile projectile)
        {
            projectile.Landed += (struck, hit) => (struck as IPhotoReceiver)?.ReceivePhoto(photo, hit);
        }

        /// <summary>
        /// 画面の中央に向かう線で狙う場所を決める。
        /// 線が相手に当たればその相手を、当たらなくても中央の近くに相手がいればその相手を狙う。
        /// </summary>
        void FindAim(Camera cam, out Vector3 aimPoint, out AimTarget target)
        {
            Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            aimPoint = ray.GetPoint(aimRange);
            target = null;

            RaycastHit[] hits = Physics.RaycastAll(ray, aimRange, aimMask, QueryTriggerInteraction.Collide);
            float nearest = float.MaxValue;
            foreach (RaycastHit hit in hits)
            {
                if (hit.transform.IsChildOf(transform) || hit.distance >= nearest || !ShotSurface.Stops(hit.collider)) continue;
                // 止めた弾の盾は、写真が通り抜けるので、狙いも通り抜ける
                if (hit.collider.TryGetComponent(out ShotShield _)) continue;
                nearest = hit.distance;
                aimPoint = hit.point;
                target = hit.collider.GetComponentInParent<AimTarget>();
            }
            if (target != null && !target.CanBeAimed) target = null;
            if (target != null) return;

            float bestShare = 1f;
            foreach (AimTarget candidate in AimTarget.Targets)
            {
                if (!candidate.CanBeAimed) continue;
                Vector3 toCandidate = candidate.AimPoint - ray.origin;
                if (toCandidate.magnitude > aimRange) continue;
                float limit = aimAssistAngle * candidate.AimAssistScale;
                if (limit <= 0f) continue;
                float share = Vector3.Angle(ray.direction, toCandidate) / limit;
                if (share < bestShare)
                {
                    bestShare = share;
                    target = candidate;
                }
            }
            if (target != null) aimPoint = target.AimPoint;
        }

        /// <summary>モンスターの写真を撮った方向に合わせて、攻撃が飛んでくる位置を決める</summary>
        Vector3 GetStrikeOrigin(AimTarget target, Photo photo)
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
