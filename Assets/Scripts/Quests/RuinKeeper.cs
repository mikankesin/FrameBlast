using FrameBlast.Player;
using FrameBlast.Residents;
using FrameBlast.Saving;
using UnityEngine;

namespace FrameBlast.Quests
{
    /// <summary>
    /// 遺跡番。メインのクエストの進み具合に合わせて、次に行く場所を教える住人。
    /// 村では、出口まで前を歩いて連れていく。そのあとは先回りして、それぞれの遺跡の前で待っている。
    /// </summary>
    [RequireComponent(typeof(Resident), typeof(ResidentMotion))]
    public class RuinKeeper : MonoBehaviour
    {
        [Tooltip("立つ場所。物語の順に並べる")]
        [SerializeField] KeeperStop[] stops = new KeeperStop[0];

        [Header("移る")]
        [Tooltip("プレイヤーがこれより離れたら、次の場所に移る（m）")]
        [SerializeField, Min(5f)] float leaveDistance = 35f;
        [Tooltip("始まってからこの時間は、近くにいてもすぐに移る（セーブを読み終わるのを待つ。秒）")]
        [SerializeField, Min(0f)] float settleTime = 1.5f;

        [Header("連れて歩く")]
        [SerializeField, Min(0.1f)] float walkSpeed = 3.4f;
        [Tooltip("プレイヤーが追いついているときの速さ")]
        [SerializeField, Min(0.1f)] float hurrySpeed = 5.2f;
        [Tooltip("これより近ければ、急ぐ（m）")]
        [SerializeField, Min(0f)] float hurryDistance = 4f;
        [Tooltip("これより離れたら、立ち止まって待つ（m）")]
        [SerializeField, Min(0f)] float waitDistance = 11f;
        [SerializeField, Min(0f)] float turnSpeed = 260f;
        [Tooltip("歩く地面のレイヤー")]
        [SerializeField] LayerMask groundMask = 1;

        Resident resident;
        ResidentMotion motion;
        QuestLog log;
        int current = -1;
        /// <summary>歩いているときの、次に通る点の番号。歩いていなければ -1</summary>
        int pathIndex = -1;

        void Awake()
        {
            resident = GetComponent<Resident>();
            motion = GetComponent<ResidentMotion>();
        }

        void OnEnable() => Resident.Talked += OnTalked;

        void OnDisable() => Resident.Talked -= OnTalked;

        void OnTalked(Resident talked)
        {
            if (talked == resident && current >= 0 && GameSaver.Current != null) GameSaver.Current.MarkSeen(stops[current].Id);
        }

        void Update()
        {
            PlayerHitReceiver player = PlayerHitReceiver.Current;
            if (player == null) return;
            if (log == null && !player.TryGetComponent(out log)) return;

            float distance = Vector3.Distance(player.transform.position, transform.position);
            if (pathIndex >= 0) Walk(player.transform.position, distance);

            int wanted = FindStop();
            if (wanted == current) return;
            bool isSettling = current < 0 || Time.timeSinceLevelLoad < settleTime;
            if (isSettling || distance > leaveDistance || stops[wanted].Spot == stops[current].Spot) MoveTo(wanted);
            else if (stops[wanted].Path != null && wanted == current + 1) StartWalk(wanted);
        }

        /// <summary>クエストが進んだところまでで、いちばん後ろの場所</summary>
        int FindStop()
        {
            for (int i = stops.Length - 1; i > 0; i--)
            {
                QuestRecord record = log.Find(stops[i].Quest.Id);
                if (record != null && record.IsStarted && record.Step >= stops[i].Step) return i;
            }
            return 0;
        }

        void MoveTo(int index)
        {
            StopWalk();
            Transform spot = stops[index].Spot;
            transform.SetPositionAndRotation(spot.position, spot.rotation);
            Take(index);
        }

        void Take(int index)
        {
            current = index;
            KeeperStop stop = stops[index];
            resident.Assign(stop.Talk, GameSaver.Current != null && GameSaver.Current.HasSeen(stop.Id));
        }

        void StartWalk(int index)
        {
            Take(index);
            pathIndex = 0;
            // 歩いている間は、話しかけられない
            resident.enabled = false;
        }

        void StopWalk()
        {
            pathIndex = -1;
            motion.Pace = 0f;
            resident.enabled = true;
        }

        void Walk(Vector3 player, float distance)
        {
            // ついてこないで離れていったら、先に行って待つ
            if (distance > leaveDistance)
            {
                MoveTo(current);
                return;
            }
            if (distance > waitDistance)
            {
                motion.Pace = 0f;
                TurnTo(player - transform.position);
                return;
            }

            KeeperStop stop = stops[current];
            bool isLast = pathIndex >= stop.Path.childCount;
            Vector3 to = (isLast ? stop.Spot : stop.Path.GetChild(pathIndex)).position - transform.position;
            to.y = 0f;
            float speed = distance < hurryDistance ? hurrySpeed : walkSpeed;
            float move = speed * Time.deltaTime;
            if (to.magnitude <= move)
            {
                if (isLast) MoveTo(current);
                else pathIndex++;
                return;
            }
            motion.Pace = speed;
            TurnTo(to);
            transform.position = OnGround(transform.position + to.normalized * move);
        }

        void TurnTo(Vector3 direction)
        {
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.01f) return;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(direction), turnSpeed * Time.deltaTime);
        }

        Vector3 OnGround(Vector3 position)
        {
            // 自分のコライダーに当たらないように、すぐ上（ひざの高さ）から調べる
            Vector3 from = position + Vector3.up * 0.6f;
            foreach (RaycastHit hit in Physics.RaycastAll(from, Vector3.down, 3f, groundMask, QueryTriggerInteraction.Ignore))
            {
                if (hit.collider.transform.IsChildOf(transform) || hit.collider.attachedRigidbody != null) continue;
                if (hit.collider is TerrainCollider) position.y = hit.point.y;
            }
            return position;
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0.5f, 1f, 0.7f, 0.9f);
            foreach (KeeperStop stop in stops)
                if (stop.Spot != null) Gizmos.DrawWireSphere(stop.Spot.position, 0.5f);
        }
    }
}
