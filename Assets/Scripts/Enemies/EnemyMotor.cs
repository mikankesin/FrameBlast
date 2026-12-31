using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Enemies
{
    /// <summary>
    /// 敵を動かす。行きたい向きと速さを受け取って、向きを変えながら進む。
    /// 前にじゃまな物があれば、横にずれて進める向きを探す。重力と、押される動きもここで行う。
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class EnemyMotor : MonoBehaviour
    {
        [Tooltip("速さが変わる速さ（m/秒²）")]
        [SerializeField, Min(0.1f)] float acceleration = 14f;
        [Tooltip("押された勢いが弱まる速さ（m/秒²）")]
        [SerializeField, Min(0.1f)] float knockbackDamping = 12f;
        [Tooltip("押される強さの倍率。重い敵は小さくする（0 なら押されない）")]
        [SerializeField, Range(0f, 1f)] float pushScale = 1f;
        [Tooltip("重力の強さ（m/秒²）")]
        [SerializeField, Min(0f)] float gravity = 20f;
        [Tooltip("じゃまな物を調べる距離（m）")]
        [SerializeField, Min(0f)] float avoidDistance = 1.5f;
        [Tooltip("じゃまな物として扱うレイヤー")]
        [SerializeField] LayerMask obstacleMask = ~0;
        [Tooltip("床のない所へは出ない。まわりに落ちる所がある足場の敵に使う")]
        [SerializeField] bool staysOnFloor;

        /// <summary>まっすぐ進めないときに、順番に試す向き（度）</summary>
        static readonly float[] avoidAngles = { 0f, 35f, -35f, 70f, -70f, 105f, -105f };
        static readonly RaycastHit[] hits = new RaycastHit[8];
        /// <summary>主人公の体の大きさ（m）と、重なったときに離れる速さ（m/秒）</summary>
        const float PlayerRadius = 0.3f;
        const float PlayerHeight = 1.6f;
        const float SeparateSpeed = 4f;
        /// <summary>これより下に床がなければ、落ちる所とみなす（m）</summary>
        const float FloorDepth = 2f;

        CharacterController controller;
        Vector3 velocity;
        Vector3 push;
        float verticalVelocity;
        Vector3 desiredVelocity;

        /// <summary>自分で進んでいる速さ（m/秒、押された動きは含まない）</summary>
        public float Speed => velocity.magnitude * SpeedScale;

        /// <summary>自分で進む速さの倍率（冷気で遅い、足止めで 0）。押された動きには影響しない</summary>
        public float SpeedScale { get; set; } = 1f;

        /// <summary>その場で止めておくか（強い一撃を受けたとき）。戻すと、続きから動く</summary>
        public bool IsHeld { get; set; }

        /// <summary>写真に撮られて止まっているか。IsHeld とは別に数える。戻すと、止まる前の勢いのまま動く</summary>
        public bool IsStopped { get; set; }

        void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        /// <summary>destination へ向かう。ignore（追っている相手）はじゃまな物とみなさない</summary>
        public void MoveTowards(Vector3 destination, float speed, float turnSpeed, Transform ignore = null)
        {
            Vector3 direction = Flat(destination - transform.position);
            if (direction.sqrMagnitude < 0.0001f)
            {
                Stop();
                return;
            }

            direction = FindOpenDirection(direction.normalized, ignore);
            Turn(direction, turnSpeed);
            // 大きく向きを変えている間は、ゆっくり進む
            float facing = Mathf.Clamp01(Vector3.Dot(transform.forward, direction));
            desiredVelocity = direction * (speed * Mathf.Lerp(0.2f, 1f, facing));
        }

        public void Stop()
        {
            desiredVelocity = Vector3.zero;
        }

        /// <summary>direction の向きに、すぐに speed の速さで進む（突進）。呼んでいる間だけ続く</summary>
        public void Dash(Vector3 direction, float speed)
        {
            desiredVelocity = Flat(direction).normalized * speed;
            velocity = desiredVelocity;
        }

        /// <summary>その場で point の方を向く</summary>
        public void Face(Vector3 point, float turnSpeed)
        {
            Vector3 direction = Flat(point - transform.position);
            if (direction.sqrMagnitude > 0.0001f) Turn(direction, turnSpeed);
        }

        /// <summary>direction の向きに押す</summary>
        public void Push(Vector3 direction, float speed)
        {
            direction = Flat(direction);
            if (direction.sqrMagnitude > 0.0001f) push = direction.normalized * (speed * pushScale);
        }

        /// <summary>offset の分だけ動かす（吹き飛ばし・吸い込み）。止まるまでに、ちょうどその距離を進む勢いで押す</summary>
        public void Shove(Vector3 offset)
        {
            offset = Flat(offset);
            Push(offset, Mathf.Sqrt(2f * knockbackDamping * offset.magnitude));
        }

        void LateUpdate()
        {
            if (!controller.enabled || IsHeld || IsStopped) return;

            float dt = Time.deltaTime;
            velocity = Vector3.MoveTowards(velocity, desiredVelocity, acceleration * dt);
            push = Vector3.MoveTowards(push, Vector3.zero, knockbackDamping * dt);
            verticalVelocity = controller.isGrounded && verticalVelocity <= 0f ? -2f : verticalVelocity - gravity * dt;
            Vector3 step = KeepOffPlayer((velocity * SpeedScale + push) * dt, dt);
            if (staysOnFloor) step = KeepOnFloor(step);
            controller.Move(step + Vector3.up * (verticalVelocity * dt));
        }

        /// <summary>主人公に重なる分の動きを取りのぞく。突進などの勢いで、上に乗り上げないようにする</summary>
        Vector3 KeepOffPlayer(Vector3 step, float dt)
        {
            PlayerHitReceiver player = PlayerHitReceiver.Current;
            if (player == null) return step;
            float scale = transform.lossyScale.x;
            Vector3 to = player.transform.position - transform.position;
            if (to.y > controller.height * scale * 0.8f || to.y < -PlayerHeight) return step;
            to.y = 0f;
            float distance = to.magnitude;
            Vector3 direction = distance > 0.01f ? to / distance : transform.forward;
            float room = distance - controller.radius * scale - PlayerRadius;
            // もう重なっていれば、少しずつ離れる
            float allowed = Mathf.Max(room, -SeparateSpeed * dt);
            float inward = Vector3.Dot(step, direction);
            return inward > allowed ? step - direction * (inward - allowed) : step;
        }

        /// <summary>床のない所へ出る動きを取りのぞく。ふちに沿っては動ける</summary>
        Vector3 KeepOnFloor(Vector3 step)
        {
            if (HasFloor(step)) return step;
            Vector3 alongX = new Vector3(step.x, 0f, 0f);
            if (HasFloor(alongX)) return alongX;
            Vector3 alongZ = new Vector3(0f, 0f, step.z);
            return HasFloor(alongZ) ? alongZ : Vector3.zero;
        }

        /// <summary>step だけ進んだ先の、体の前の端に床があるか</summary>
        bool HasFloor(Vector3 step)
        {
            if (step.sqrMagnitude < 1e-8f) return true;
            float reach = controller.radius * transform.lossyScale.x + 0.1f;
            Vector3 origin = transform.position + step + step.normalized * reach + Vector3.up;
            return Physics.Raycast(origin, Vector3.down, 1f + FloorDepth, obstacleMask, QueryTriggerInteraction.Ignore);
        }

        void Turn(Vector3 direction, float turnSpeed)
        {
            Quaternion target = Quaternion.LookRotation(direction, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, target, turnSpeed * Time.deltaTime);
        }

        /// <summary>じゃまな物がない向きを探す。どこも空いていなければ、元の向きのまま</summary>
        Vector3 FindOpenDirection(Vector3 direction, Transform ignore)
        {
            foreach (float angle in avoidAngles)
            {
                Vector3 candidate = Quaternion.Euler(0f, angle, 0f) * direction;
                if (!IsBlocked(candidate, ignore)) return candidate;
            }
            return direction;
        }

        bool IsBlocked(Vector3 direction, Transform ignore)
        {
            float radius = controller.radius * transform.lossyScale.x * 0.8f;
            Vector3 origin = transform.TransformPoint(controller.center) + Vector3.up * 0.1f;
            int count = Physics.SphereCastNonAlloc(origin, radius, direction, hits, avoidDistance, obstacleMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                Transform other = hits[i].transform;
                if (other.IsChildOf(transform) || (ignore != null && other.IsChildOf(ignore))) continue;
                // 登れる坂は、じゃまな物ではない
                if (hits[i].distance > 0f && Vector3.Angle(hits[i].normal, Vector3.up) <= controller.slopeLimit) continue;
                return true;
            }
            return false;
        }

        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
    }
}
