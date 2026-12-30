using System.Collections.Generic;
using FrameBlast.Abilities;
using FrameBlast.Audio;
using FrameBlast.Combat;
using FrameBlast.Effects;
using FrameBlast.Enemies;
using FrameBlast.Photography;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Bosses
{
    /// <summary>
    /// 【霧鏡のフクロウ】姿を消す。消えている間は、「見通す」モードで構えたときだけ、うっすら見える（GhostView）。
    /// 消えたまま光の玉を撃ってくる。写真に撮ると姿が現れて、しばらく動けなくなる。
    /// 段階が進むと、消えるたびにまぼろし（EyeDecoy）が混じる。
    /// </summary>
    [RequireComponent(typeof(EnemyBrain), typeof(PhotoSubject), typeof(EyeArmor))]
    [RequireComponent(typeof(GhostView))]
    public class EyeVeil : MonoBehaviour
    {
        /// <summary>まぼろしを置く場所を探す回数</summary>
        const int PlaceTries = 12;

        [Tooltip("ふだんの見た目。消えている間は隠す")]
        [SerializeField] Renderer[] bodies = new Renderer[0];
        [Tooltip("ふだんから出ている光など。消えている間は隠す")]
        [SerializeField] GameObject[] attachments = new GameObject[0];

        [Header("時間（秒）")]
        [Tooltip("戦いが始まってから、初めて消えるまでの時間")]
        [SerializeField, Min(0f)] float firstDelay = 6f;
        [Tooltip("姿を現してから、次に消えるまでの時間の範囲")]
        [SerializeField] Vector2 visibleTime = new Vector2(6f, 9f);
        [Tooltip("撮られなければ、この時間で姿を現す")]
        [SerializeField, Min(0.1f)] float hiddenTime = 18f;
        [Tooltip("撮られたときに、動けなくなる時間")]
        [SerializeField, Min(0.1f)] float exposedTime = 4.5f;

        [Header("まぼろし（段階が進んでから）")]
        [SerializeField] EyeDecoy decoyPrefab;
        [SerializeField, Min(0)] int decoyCount = 2;
        [Tooltip("相手から離して置く距離の範囲（m）")]
        [SerializeField] Vector2 decoyDistance = new Vector2(8f, 14f);
        [Tooltip("まぼろし・本物どうしの間の距離（m）")]
        [SerializeField, Min(0f)] float decoySpacing = 6f;
        [Tooltip("まぼろしの体の半径（m）。壁や柱に重ならないように置く")]
        [SerializeField, Min(0.1f)] float decoyRadius = 1.8f;
        [SerializeField] LayerMask obstacleMask = ~0;

        [Header("演出")]
        [SerializeField] OneShotEffect vanishEffect;
        [SerializeField] SoundData vanishSound;
        [SerializeField] SoundData appearSound;

        readonly List<EyeDecoy> decoys = new List<EyeDecoy>();
        EnemyBrain brain;
        EyeArmor armor;
        CombatTarget target;
        PhotoSubject subject;
        GhostView ghost;
        BossPhases phases;
        EnemyAttack[] attacks;
        float changeTime = float.PositiveInfinity;
        bool hasStarted;
        bool usesDecoys;

        /// <summary>姿を消しているか</summary>
        public bool IsHidden { get; private set; }

        void Awake()
        {
            brain = GetComponent<EnemyBrain>();
            armor = GetComponent<EyeArmor>();
            target = GetComponent<CombatTarget>();
            subject = GetComponent<PhotoSubject>();
            ghost = GetComponent<GhostView>();
            phases = GetComponent<BossPhases>();
            attacks = GetComponents<EnemyAttack>();
        }

        void OnEnable()
        {
            subject.Exposed += OnExposed;
            if (phases != null) phases.Advanced += OnAdvanced;
        }

        void OnDisable()
        {
            subject.Exposed -= OnExposed;
            if (phases != null) phases.Advanced -= OnAdvanced;
            // シーンが閉じるときは、エフェクトを出さない
            if (IsHidden && gameObject.scene.isLoaded) SetHidden(false);
        }

        /// <summary>段階が進んだら、ほえ終わるとすぐに、まぼろしと一緒に消える</summary>
        void OnAdvanced(int phase)
        {
            usesDecoys = true;
            changeTime = Time.time;
        }

        void Update()
        {
            if (IsHidden)
            {
                // 追うか、撃っている間だけ隠れていられる。攻撃の途中では現れない
                bool isChasing = brain.State == EnemyState.Chase;
                if (!isChasing && brain.State != EnemyState.Attack || isChasing && Time.time >= changeTime) SetHidden(false);
                return;
            }
            if (brain.State != EnemyState.Chase) return;
            if (!hasStarted)
            {
                hasStarted = true;
                changeTime = Time.time + firstDelay;
            }
            if (Time.time >= changeTime) SetHidden(true);
        }

        void OnExposed(Photo photo)
        {
            if (!IsHidden || !ghost.Develops(photo)) return;
            SetHidden(false);
            armor.Expose(exposedTime);
        }

        void SetHidden(bool hidden)
        {
            IsHidden = hidden;
            ghost.IsHidden = hidden;
            target.IsConcealed = hidden;
            changeTime = Time.time + (hidden ? hiddenTime : Random.Range(visibleTime.x, visibleTime.y));
            foreach (Renderer body in bodies) if (body != null) body.enabled = !hidden;
            foreach (GameObject attachment in attachments) if (attachment != null) attachment.SetActive(!hidden);
            // 見えない相手に、よけようのない攻撃はさせない。光の玉だけにする
            foreach (EnemyAttack attack in attacks) attack.IsSuppressed = hidden && !(attack is EnemyShootAttack);
            EffectPlayer.PlayAt(vanishEffect, armor.transform.position + Vector3.up * 2f, Quaternion.identity);
            SoundPlayer.PlayAt(hidden ? vanishSound : appearSound, transform.position);

            ClearDecoys();
            if (hidden && usesDecoys) PlaceDecoys();
        }

        // ---- まぼろし ----

        void PlaceDecoys()
        {
            PlayerHitReceiver player = PlayerHitReceiver.Current;
            if (decoyPrefab == null || player == null) return;
            for (int i = 0; i < decoyCount; i++)
            {
                if (!TryFindPlace(player.transform.position, out Vector3 place)) continue;
                EyeDecoy decoy = Instantiate(decoyPrefab, place, Quaternion.identity);
                decoy.Popped += OnPopped;
                decoys.Add(decoy);
            }
        }

        /// <summary>相手のまわりで、壁や柱、ほかの瞳に重ならない場所を探す</summary>
        bool TryFindPlace(Vector3 center, out Vector3 place)
        {
            for (int i = 0; i < PlaceTries; i++)
            {
                Vector3 direction = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward;
                float distance = Random.Range(decoyDistance.x, decoyDistance.y);
                place = center + direction * distance;
                place.y = transform.position.y;
                Vector3 eyes = center + Vector3.up * 2.4f;
                if (Physics.SphereCast(eyes, decoyRadius * 0.5f, direction, out _, distance + decoyRadius, obstacleMask, QueryTriggerInteraction.Ignore)) continue;
                if (IsFarEnough(place)) return true;
            }
            place = default;
            return false;
        }

        bool IsFarEnough(Vector3 place)
        {
            if (Vector3.Distance(place, transform.position) < decoySpacing) return false;
            foreach (EyeDecoy decoy in decoys)
                if (decoy != null && Vector3.Distance(place, decoy.transform.position) < decoySpacing) return false;
            return true;
        }

        void OnPopped(EyeDecoy decoy) => decoys.Remove(decoy);

        void ClearDecoys()
        {
            foreach (EyeDecoy decoy in decoys) if (decoy != null) Destroy(decoy.gameObject);
            decoys.Clear();
        }
    }
}
