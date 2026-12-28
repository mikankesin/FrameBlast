using System;
using System.Collections.Generic;
using FrameBlast.Combat;
using FrameBlast.Photography;
using FrameBlast.Player;
using UnityEngine;
using Random = UnityEngine.Random;

namespace FrameBlast.Enemies
{
    /// <summary>
    /// 敵の頭。今の状態（EnemyState）を決めて、動き・アニメーション・攻撃の部品に指示する。
    /// うろうろ → 気づく → 追う → 攻撃。見失うと縄張りに戻る。
    /// 攻撃を受けるとひるみ、コンボの「転倒」で倒れ、凍結・感電の間は動けない。
    /// 足止めされるとその場から動けず、帯電しているとときどき一瞬ひるむ。
    /// EnemyGuard が付いていれば、ひるんだあとに守ることがある。
    /// EnemyHitStop が付いていれば、強い一撃を受けたときに一瞬止まる。
    /// EnemyData の設定しだいで、仲間に知らせて群れで襲ったり、攻撃のあとにいったん離れたりする。
    /// ボス（EnemyData の steadfast）はひるまず、構えを崩されたとき（Topple）だけ倒れる。
    /// 写真に撮られて止まっている間（IsStopped）は、攻撃の途中でもそのまま固まり、終わると続きから動く。
    /// EnemyAmbush が付いていれば、うろうろせずに物のふりをして待ちぶせする。体力が 0 になると倒れて消える。
    /// プレイヤーから遠く離れている間は、処理を軽くするために動きを止めて休む。
    /// </summary>
    [RequireComponent(typeof(CombatTarget), typeof(EnemyMotor), typeof(EnemySenses))]
    [RequireComponent(typeof(EnemyAnimator))]
    public class EnemyBrain : MonoBehaviour, IPhotoMotion
    {
        /// <summary>倒れたあと・捕まったあとに、縮んで消えるまでの時間（秒）</summary>
        public const float ShrinkTime = 0.4f;
        /// <summary>捕まってから、縮み始めるまでの時間（秒）。写真の絵は撮ったフレームの終わりにできるので、それまでは縮めない</summary>
        public const float CaptureHoldTime = 0.35f;
        const float ArriveDistance = 0.6f;
        const float WanderTimeout = 8f;
        /// <summary>プレイヤーがこれより離れたら休む（m）。どの敵の気づく距離・追うのをやめる距離よりも遠くする</summary>
        const float SleepDistance = 70f;
        /// <summary>プレイヤーがこれより近づいたら起きる（m）。境目で切り替わり続けないように、休む距離より近くする</summary>
        const float WakeDistance = 60f;
        /// <summary>出てきてから休めるようになるまでの時間（秒）。地面に着いて、最初の姿勢になるのを待つ</summary>
        const float SleepDelay = 2f;

        /// <summary>今シーンにいる敵（仲間に知らせるのに使う）</summary>
        static readonly List<EnemyBrain> active = new List<EnemyBrain>();

        /// <summary>プレイヤーと戦っている敵がいるか（戦闘の BGM に使う）</summary>
        public static bool AnyFighting
        {
            get
            {
                foreach (EnemyBrain enemy in active) if (enemy.IsFighting) return true;
                return false;
            }
        }

        [SerializeField] EnemyData data;

        CombatTarget combat;
        Health health;
        ElementStatus status;
        EnemyMotor motor;
        EnemySenses senses;
        EnemyAnimator body;
        PhotoSubject subject;
        EnemyAttack[] attacks;
        EnemyGuard guard;
        EnemyAmbush ambush;
        EnemyHitStop hitStop;
        CharacterController controller;

        EnemyState state;
        float stateTime;
        float stateDuration;
        EnemyAttack currentAttack;
        Vector3 home;
        Vector3 wanderPoint;
        Vector3 retreatDirection;
        bool isWalking;
        float nextFlinchTime;
        float nextAttackTime;
        Vector3 fullScale;
        Vector3 capturedPosition;
        bool isAsleep;
        bool isStopped;
        float sleepableTime;

        /// <summary>状態が変わったとき（演出・音に使う）</summary>
        public event Action<EnemyState> StateChanged;
        /// <summary>倒れて消えるとき</summary>
        public event Action<EnemyBrain> Removed;

        public EnemyState State => state;

        /// <summary>プレイヤーに気づいて追い始めてから、見失うか倒れるまで</summary>
        public bool IsFighting
        {
            get
            {
                switch (state)
                {
                    case EnemyState.Wander:
                    case EnemyState.Disguise:
                    case EnemyState.Return:
                    case EnemyState.Dead:
                    case EnemyState.Captured:
                        return false;
                    case EnemyState.Notice:
                        // ボスは、戦いの途中でもほえる
                        return data.steadfast;
                    default:
                        return true;
                }
            }
        }

        public EnemyData Data => data;

        /// <summary>写真から移された動き。その間に撮ると、また写真に写る</summary>
        public PhotoMotion CarriedMotion { get; set; }

        /// <summary>今、写真に写る動き（攻撃の突進・回転か、写真から移された動き）</summary>
        public PhotoMotion CurrentMotion
        {
            get
            {
                if (isStopped) return PhotoMotion.None;
                if (state == EnemyState.Attack && currentAttack != null) return currentAttack.Motion;
                return CarriedMotion;
            }
        }

        /// <summary>攻撃を始めてよいか。姿を消しているボスなどが、少しの間だけ止める</summary>
        public bool CanAttack { get; set; } = true;

        /// <summary>
        /// 写真に撮られて、その場で止まっているか。状態も攻撃もそこで止まり、戻すと続きから動く。
        /// 止めておく時間は、付けた側（EnemyPhotoStop）が決める。
        /// </summary>
        public bool IsStopped
        {
            get => isStopped;
            set
            {
                isStopped = value;
                motor.IsStopped = value;
                body.SetStopped(value);
            }
        }

        /// <summary>体の範囲（ワールド）。倒れたあとや捕まったあとでも分かる</summary>
        public Bounds BodyBounds
        {
            get
            {
                Vector3 size = new Vector3(controller.radius * 2f, controller.height, controller.radius * 2f);
                return new Bounds(transform.TransformPoint(controller.center), Vector3.Scale(size, transform.lossyScale));
            }
        }

        /// <summary>動けないか（凍結・感電・転倒・写真で止まっている）。その間は、捕まえやすくなる</summary>
        bool IsHelpless => isStopped || state == EnemyState.Down || state == EnemyState.Immobilized;

        /// <summary>体力の割合がこれ以下なら捕まえられる（0〜1）</summary>
        public float CaptureRatio => IsHelpless ? Mathf.Max(data.captureRatio, data.captureHelplessRatio) : data.captureRatio;

        /// <summary>今、使い捨てカメラで捕まえられるか</summary>
        public bool CanBeCaptured => state != EnemyState.Dead && state != EnemyState.Captured && health.Ratio <= CaptureRatio;

        void Awake()
        {
            combat = GetComponent<CombatTarget>();
            health = GetComponent<Health>();
            status = GetComponent<ElementStatus>();
            motor = GetComponent<EnemyMotor>();
            senses = GetComponent<EnemySenses>();
            body = GetComponent<EnemyAnimator>();
            subject = GetComponent<PhotoSubject>();
            attacks = GetComponents<EnemyAttack>();
            guard = GetComponent<EnemyGuard>();
            ambush = GetComponent<EnemyAmbush>();
            hitStop = GetComponent<EnemyHitStop>();
            home = transform.position;
            fullScale = transform.localScale;
            controller = GetComponent<CharacterController>();
        }

        void OnEnable()
        {
            active.Add(this);
            combat.HitReceived += OnHit;
            combat.ComboReceived += OnCombo;
            combat.Reacted += OnReacted;
            combat.Shoved += motor.Shove;
            if (status != null) status.Twitched += OnTwitched;
            health.Died += OnDied;
        }

        void OnDisable()
        {
            active.Remove(this);
            combat.HitReceived -= OnHit;
            combat.ComboReceived -= OnCombo;
            combat.Reacted -= OnReacted;
            combat.Shoved -= motor.Shove;
            if (status != null) status.Twitched -= OnTwitched;
            health.Died -= OnDied;
        }

        void Start()
        {
            // 待ちぶせする敵は、置かれた場所を守る（群れの中心に集まらないように）
            if (ambush != null) home = transform.position;
            if (state == EnemyState.Wander) Rest();
            sleepableTime = Time.time + SleepDelay;
        }

        /// <summary>縄張りの中心を決める（EnemySpawner から呼ぶ）</summary>
        public void SetHome(Vector3 center)
        {
            home = center;
        }

        void Update()
        {
            if (isStopped) return;
            UpdateSleep();
            if (isAsleep || (hitStop != null && hitStop.IsActive)) return;

            stateTime += Time.deltaTime;
            if (state == EnemyState.Dead || state == EnemyState.Captured)
            {
                UpdateVanish();
                return;
            }

            // 構えが崩れて倒れているボスは、凍っても倒れたままにする
            bool toppled = data.steadfast && state == EnemyState.Down;
            bool immobilized = status != null && status.IsImmobilized && !toppled;
            if (immobilized && state != EnemyState.Immobilized) EnterImmobilized();
            if (status != null) motor.SpeedScale = status.SpeedScale;

            PlayerHitReceiver player = PlayerHitReceiver.Current;
            switch (state)
            {
                case EnemyState.Wander: UpdateWander(player); break;
                case EnemyState.Disguise: UpdateDisguise(player); break;
                case EnemyState.Notice: UpdateNotice(player); break;
                case EnemyState.Chase: UpdateChase(player); break;
                case EnemyState.Attack: UpdateAttack(player); break;
                case EnemyState.Retreat: UpdateRetreat(player); break;
                case EnemyState.Guard: UpdateGuard(player); break;
                case EnemyState.Flinch:
                    motor.Stop();
                    if (stateTime < stateDuration) break;
                    if (guard != null && guard.CanRaise) StartGuard();
                    else Recover();
                    break;
                case EnemyState.Down:
                    motor.Stop();
                    if (stateTime >= stateDuration) Recover();
                    break;
                case EnemyState.Immobilized:
                    motor.Stop();
                    // 感電している間に凍ることも、その逆もある
                    body.SetFrozen(status.Has(ElementCondition.Frozen));
                    if (!immobilized) Recover();
                    break;
                case EnemyState.Return: UpdateReturn(player); break;
            }
        }

        // ---- 遠くにいる間は休む ----

        void UpdateSleep()
        {
            // 戦っている途中や、縄張りに戻る途中では休まない
            bool resting = state == EnemyState.Wander || state == EnemyState.Disguise;
            PlayerHitReceiver player = PlayerHitReceiver.Current;
            if (!resting || player == null || Time.time < sleepableTime || (status != null && status.IsImmobilized))
            {
                SetAsleep(false);
                return;
            }
            SetAsleep(FlatDistance(player.transform.position) > (isAsleep ? WakeDistance : SleepDistance));
        }

        void SetAsleep(bool asleep)
        {
            if (isAsleep == asleep) return;
            isAsleep = asleep;
            motor.enabled = !asleep;
            body.SetPaused(asleep);
        }

        // ---- うろうろ・気づく ----

        /// <summary>縄張りで相手を待つ。待ちぶせする敵は物のふりをし、ほかの敵はうろうろする</summary>
        void Rest()
        {
            if (ambush != null)
            {
                SetState(EnemyState.Disguise, 0f);
                body.Play(ambush.DisguiseState);
                return;
            }
            SetState(EnemyState.Wander, 0f);
            // 同時に置いた敵が、そろって動き出さないように、待つ時間をばらつかせる
            StartWaiting();
        }

        void UpdateDisguise(PlayerHitReceiver player)
        {
            motor.Stop();
            if (player == null || FlatDistance(player.transform.position) > ambush.TriggerRange) return;
            if (!senses.HasLineOfSight(player.transform, player.AimPoint)) return;
            SetState(EnemyState.Notice, ambush.RevealTime);
            body.Play(ambush.RevealState);
        }

        void StartWaiting()
        {
            isWalking = false;
            stateTime = 0f;
            stateDuration = Random.Range(data.wanderWait.x, data.wanderWait.y);
        }

        void UpdateWander(PlayerHitReceiver player)
        {
            if (TryNotice(player)) return;

            if (!isWalking)
            {
                motor.Stop();
                if (stateTime < stateDuration) return;
                Vector2 offset = Random.insideUnitCircle * data.wanderRadius;
                wanderPoint = home + new Vector3(offset.x, 0f, offset.y);
                isWalking = true;
                stateTime = 0f;
                return;
            }

            motor.MoveTowards(wanderPoint, data.walkSpeed, data.turnSpeed);
            if (FlatDistance(wanderPoint) < ArriveDistance || stateTime > WanderTimeout) StartWaiting();
        }

        bool TryNotice(PlayerHitReceiver player)
        {
            if (player == null || !senses.CanNotice(player.transform, player.AimPoint, data)) return false;
            StartNotice();
            AlertGroup();
            return true;
        }

        /// <summary>すぐに気づかせる（戦いの途中で出てくる敵）</summary>
        public void Alert()
        {
            if (state == EnemyState.Wander) StartNotice();
        }

        void StartNotice()
        {
            SetState(EnemyState.Notice, data.noticeTime);
            body.Play(EnemyAnimator.Notice);
        }

        /// <summary>近くにいる同じ種類の仲間にも気づかせる</summary>
        void AlertGroup()
        {
            if (data.alertRadius <= 0f) return;
            foreach (EnemyBrain other in active)
            {
                if (other == this || other.data != data || other.state != EnemyState.Wander) continue;
                if (FlatDistance(other.transform.position) <= data.alertRadius) other.StartNotice();
            }
        }

        void UpdateNotice(PlayerHitReceiver player)
        {
            motor.Stop();
            if (player != null) motor.Face(player.transform.position, data.turnSpeed);
            if (stateTime < stateDuration) return;
            // 群れが同時に攻撃してこないように、最初の攻撃をずらす
            // 待ちぶせは不意打ちなので、すぐに攻撃する
            nextAttackTime = ambush != null ? Time.time : Time.time + Random.Range(0f, 1.2f);
            StartChase();
        }

        // ---- 追う・攻撃 ----

        void StartChase()
        {
            SetState(EnemyState.Chase, 0f);
            body.Play(EnemyAnimator.Locomotion);
        }

        /// <summary>動けない状態から立ち直る。すぐには攻撃しない（反撃や離れるすきを残す）</summary>
        void Recover()
        {
            nextAttackTime = Time.time + data.recoverTime * Random.Range(1f, 1.6f);
            StartChase();
        }

        void UpdateChase(PlayerHitReceiver player)
        {
            if (player == null || FlatDistance(player.transform.position) > data.loseRange || FlatDistance(home) > data.leashRange)
            {
                SetState(EnemyState.Return, 0f);
                return;
            }

            Vector3 target = player.transform.position;
            float distance = FlatDistance(target);
            EnemyAttack attack = ChooseAttack(distance);
            if (attack != null && senses.HasLineOfSight(player.transform, player.AimPoint))
            {
                currentAttack = attack;
                SetState(EnemyState.Attack, attack.Duration);
                body.Play(attack.AnimationState);
                attack.Begin();
                return;
            }

            if (distance > data.keepDistance)
            {
                motor.MoveTowards(target, data.chaseSpeed, data.turnSpeed, player.transform);
            }
            else
            {
                motor.Stop();
                motor.Face(target, data.turnSpeed);
            }
        }

        /// <summary>今の距離で使える攻撃から 1 つ選ぶ。なければ null</summary>
        EnemyAttack ChooseAttack(float distance)
        {
            if (!CanAttack || Time.time < nextAttackTime) return null;

            EnemyAttack chosen = null;
            int usable = 0;
            foreach (EnemyAttack attack in attacks)
            {
                if (!attack.enabled || !attack.CanUse(distance)) continue;
                usable++;
                if (Random.Range(0, usable) == 0) chosen = attack;
            }
            return chosen;
        }

        void UpdateAttack(PlayerHitReceiver player)
        {
            motor.Stop();
            if (player != null && stateTime < currentAttack.TrackTime) motor.Face(player.transform.position, data.turnSpeed);
            if (!currentAttack.Tick(player)) return;
            currentAttack = null;
            if (data.retreatTime > 0f) StartRetreat(player);
            else StartChase();
        }

        /// <summary>離れる向きを決める。まっすぐ後ろではなく、左右どちらかにそれる</summary>
        void StartRetreat(PlayerHitReceiver player)
        {
            Vector3 away = player != null ? transform.position - player.transform.position : -transform.forward;
            away.y = 0f;
            if (away.sqrMagnitude < 0.01f) away = -transform.forward;
            float side = Random.Range(25f, 65f) * (Random.value < 0.5f ? -1f : 1f);
            retreatDirection = Quaternion.Euler(0f, side, 0f) * away.normalized;
            SetState(EnemyState.Retreat, data.retreatTime * Random.Range(0.8f, 1.3f));
            body.Play(EnemyAnimator.Locomotion);
        }

        void UpdateRetreat(PlayerHitReceiver player)
        {
            motor.MoveTowards(transform.position + retreatDirection * 5f, data.chaseSpeed, data.turnSpeed, player != null ? player.transform : null);
            if (stateTime >= stateDuration) StartChase();
        }

        void UpdateReturn(PlayerHitReceiver player)
        {
            // 縄張りの近くまで戻るまでは、気づき直さない（境目で行ったり来たりしないように）
            // 待ちぶせする敵は、元の場所で物のふりをするまで気づかない
            if (ambush == null && FlatDistance(home) < data.wanderRadius && TryNotice(player)) return;

            motor.MoveTowards(home, data.walkSpeed * 1.5f, data.turnSpeed);
            if (FlatDistance(home) >= ArriveDistance && stateTime < 60f) return;
            Rest();
        }

        // ---- 守る ----

        void StartGuard()
        {
            SetState(EnemyState.Guard, guard.Duration);
            guard.Raise();
            body.Play(guard.AnimationState);
        }

        void UpdateGuard(PlayerHitReceiver player)
        {
            motor.Stop();
            if (player != null) motor.Face(player.transform.position, data.turnSpeed * 0.3f);
            if (stateTime < stateDuration) return;
            // 守り終わったら、すぐに攻撃してくる
            nextAttackTime = Time.time;
            StartChase();
        }

        // ---- 攻撃を受けたとき ----

        void OnHit(Hit hit)
        {
            // 倒されたときも、仲間は気づく
            AlertGroup();
            if (health.IsDead) return;
            if (state == EnemyState.Down || state == EnemyState.Immobilized) return;
            if (state == EnemyState.Guard)
            {
                body.Play(guard.HitAnimationState);
                return;
            }

            if (!data.steadfast && Time.time >= nextFlinchTime)
            {
                CancelAttack();
                nextFlinchTime = Time.time + data.flinchTime + data.flinchCooldown;
                motor.Push(hit.Direction, data.knockback);
                SetState(EnemyState.Flinch, data.flinchTime);
                body.Play(EnemyAnimator.Flinch);
            }
            else if (state == EnemyState.Wander || state == EnemyState.Disguise || state == EnemyState.Notice || state == EnemyState.Return)
            {
                StartChase();
            }
        }

        void OnReacted(ElementReaction reaction)
        {
            if (health.IsDead || state != EnemyState.Guard || !reaction.BreaksGuard) return;
            SetState(EnemyState.Flinch, data.flinchTime);
            body.Play(EnemyAnimator.Flinch);
        }

        /// <summary>帯電して、一瞬ひるむ。攻撃の途中なら止まる</summary>
        void OnTwitched()
        {
            bool canTwitch = IsFighting && !isStopped && !data.steadfast && state != EnemyState.Down && state != EnemyState.Immobilized && state != EnemyState.Guard && state != EnemyState.Flinch;
            if (canTwitch) Stagger(status.Rules.TwitchDuration);
        }

        /// <summary>攻撃の途中でも、time 秒だけひるませる（帯電・隠れているところを撮られたとき）</summary>
        public void Stagger(float time)
        {
            if (health.IsDead || state == EnemyState.Captured) return;
            CancelAttack();
            SetState(EnemyState.Flinch, time);
            body.Play(EnemyAnimator.Flinch);
        }

        void OnCombo(IReadOnlyList<ComboKind> combos)
        {
            if (health.IsDead || data.steadfast || state == EnemyState.Immobilized) return;
            foreach (ComboKind combo in combos)
            {
                if (combo != ComboKind.Topple) continue;
                CancelAttack();
                SetState(EnemyState.Down, data.downTime);
                body.Play(EnemyAnimator.Down);
                return;
            }
        }

        /// <summary>構えを崩して、time 秒だけ倒れさせる（ボス）</summary>
        public void Topple(float time)
        {
            if (health.IsDead) return;
            CancelAttack();
            body.SetFrozen(false);
            SetState(EnemyState.Down, time);
            body.Play(EnemyAnimator.Down);
        }

        /// <summary>その場でほえる。終わると、また追ってくる（ボスの段階が進んだとき）</summary>
        public void Roar(float time)
        {
            if (health.IsDead) return;
            CancelAttack();
            SetState(EnemyState.Notice, time);
            body.Play(EnemyAnimator.Notice);
        }

        void EnterImmobilized()
        {
            CancelAttack();
            SetState(EnemyState.Immobilized, 0f);
            // 凍結はその場で固まり、感電はふらつく
            if (status.Has(ElementCondition.Frozen)) body.SetFrozen(true);
            else body.Play(EnemyAnimator.Down);
        }

        void CancelAttack()
        {
            if (currentAttack == null) return;
            currentAttack.Cancel();
            currentAttack = null;
        }

        // ---- 倒れる ----

        void OnDied()
        {
            CancelAttack();
            motor.Stop();
            SetState(EnemyState.Dead, data.corpseTime);
            body.SetFrozen(false);
            body.Play(EnemyAnimator.Die);

            Withdraw();
        }

        /// <summary>捕まえて、連れていく。倒したことにはならないので、コインも素材も落とさない</summary>
        public void Capture()
        {
            CancelAttack();
            motor.Stop();
            // 燃えていても、消えるまでの間に倒れないようにする
            if (status != null) status.enabled = false;
            if (TryGetComponent(out ConditionVisuals visuals)) visuals.StopAll();
            SetState(EnemyState.Captured, CaptureHoldTime);
            capturedPosition = transform.position;
            body.SetFrozen(true);
            Withdraw();
        }

        /// <summary>狙えない・撮れない・ぶつからないようにする（倒れた・捕まった）</summary>
        void Withdraw()
        {
            combat.enabled = false;
            if (subject != null) subject.enabled = false;
            controller.enabled = false;
        }

        void UpdateVanish()
        {
            float t = (stateTime - stateDuration) / ShrinkTime;
            if (t <= 0f) return;
            if (t >= 1f)
            {
                Removed?.Invoke(this);
                Destroy(gameObject);
                return;
            }
            if (state == EnemyState.Captured) ShrinkToCenter(t);
            else transform.localScale = fullScale * (1f - t);
        }

        /// <summary>体の真ん中に向けて、細くなりながら吸い込まれるように縮む</summary>
        void ShrinkToCenter(float t)
        {
            float height = 1f - t * t * t;
            float width = 1f - t * t * 0.6f - t * 0.4f;
            transform.localScale = Vector3.Scale(fullScale, new Vector3(width, height, width));
            transform.position = capturedPosition + Vector3.up * (controller.center.y * fullScale.y * (1f - height));
        }

        void SetState(EnemyState next, float duration)
        {
            bool changed = state != next;
            if (guard != null && next != EnemyState.Guard) guard.Lower();
            state = next;
            if (subject != null) subject.IsDisguised = next == EnemyState.Disguise;
            stateTime = 0f;
            stateDuration = duration;
            if (changed) StateChanged?.Invoke(next);
        }

        float FlatDistance(Vector3 point)
        {
            Vector3 to = point - transform.position;
            return new Vector2(to.x, to.z).magnitude;
        }

        void OnDrawGizmosSelected()
        {
            if (data == null) return;
            Vector3 center = Application.isPlaying ? home : transform.position;
            Gizmos.color = new Color(0.3f, 0.9f, 0.4f, 0.6f);
            Gizmos.DrawWireSphere(center, data.wanderRadius);
            Gizmos.color = new Color(1f, 0.8f, 0.2f, 0.6f);
            Gizmos.DrawWireSphere(transform.position, data.sightRange);
        }
    }
}
