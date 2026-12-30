using DG.Tweening;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Residents
{
    /// <summary>
    /// 住人のしぐさ。息をして、近くに来た人の方へ顔を向ける。
    /// 写真を待っている間はうつむきがちで、頭の上に印が出る。受け取ると、跳ねて喜び、そのあとは顔を上げている。
    /// </summary>
    [RequireComponent(typeof(Resident))]
    public class ResidentMotion : MonoBehaviour
    {
        [Header("体")]
        [SerializeField] Transform body;
        [SerializeField] Transform head;
        [SerializeField] Transform leftArm;
        [SerializeField] Transform rightArm;
        [Tooltip("写真を待っている間だけ出す、頭の上の印")]
        [SerializeField] Transform mark;

        [Header("しぐさ")]
        [Tooltip("息をする速さ（1 秒あたりの回数）")]
        [SerializeField, Min(0f)] float breathRate = 0.28f;
        [Tooltip("息をするときの、体の伸び縮み")]
        [SerializeField, Range(0f, 0.1f)] float breathSize = 0.012f;
        [Tooltip("腕のゆれ（度）")]
        [SerializeField, Min(0f)] float armSwing = 3f;
        [Tooltip("この距離まで来た人の方を見る（m）")]
        [SerializeField, Min(0f)] float lookDistance = 7f;
        [Tooltip("首を回せる角度（左右、度）")]
        [SerializeField, Range(0f, 90f)] float lookAngle = 65f;
        [SerializeField, Min(0f)] float lookSpeed = 140f;
        [Tooltip("写真を待っている間に、うつむく角度（度）")]
        [SerializeField, Range(0f, 40f)] float sadAngle = 13f;
        [Tooltip("これより遠いときは、動きを休む（m）")]
        [SerializeField, Min(1f)] float activeDistance = 45f;

        [Header("歩く")]
        [Tooltip("1 歩で進む長さ（m）")]
        [SerializeField, Min(0.1f)] float strideLength = 0.75f;
        [Tooltip("歩くときの、体の上下（m）")]
        [SerializeField, Min(0f)] float strideHeight = 0.05f;
        [Tooltip("歩くときの、体のゆれと腕の振り（度）")]
        [SerializeField, Min(0f)] float strideRoll = 3f;
        [SerializeField, Min(0f)] float strideSwing = 32f;

        [Header("喜ぶ")]
        [SerializeField, Min(0f)] float hopHeight = 0.28f;
        [SerializeField, Min(0.05f)] float hopTime = 0.38f;
        [SerializeField, Min(1)] int hopCount = 3;
        [Tooltip("喜んで腕を上げる角度（度）")]
        [SerializeField] float cheerAngle = 135f;

        Resident resident;
        Quaternion headRest;
        Quaternion leftRest;
        Quaternion rightRest;
        Vector3 bodyRest;
        Quaternion bodyTurn;
        Vector3 markRest;
        float phase;
        float yaw;
        float cheer;
        float hop;
        float step;
        float walk;

        /// <summary>歩いている速さ（m/秒）。止まっていれば 0</summary>
        public float Pace { get; set; }

        void Awake()
        {
            resident = GetComponent<Resident>();
            headRest = head.localRotation;
            leftRest = leftArm.localRotation;
            rightRest = rightArm.localRotation;
            bodyRest = body.localPosition;
            bodyTurn = body.localRotation;
            if (mark != null) markRest = mark.localPosition;
            // 並んでいる住人の動きがそろわないように、場所でずらす
            phase = Mathf.Repeat(transform.position.x * 0.37f + transform.position.z * 0.61f, 1f) * Mathf.PI * 2f;
        }

        void OnEnable() => resident.Cheered += OnCheered;

        void OnDisable()
        {
            resident.Cheered -= OnCheered;
            this.DOKill();
        }

        // 会話の画面は時間を止めるので、止まっていても動く時間で進める
        void OnCheered()
        {
            this.DOKill();
            DOTween.Sequence().SetTarget(this).SetUpdate(true)
                .Append(DOTween.To(() => cheer, value => cheer = value, 1f, 0.2f))
                .Join(DOTween.To(() => hop, value => hop = value, 1f, hopTime * 0.5f).SetEase(Ease.OutQuad).SetLoops(hopCount * 2, LoopType.Yoyo))
                .Append(DOTween.To(() => cheer, value => cheer = value, 0f, 0.5f));
        }

        void LateUpdate()
        {
            // 目印は遠くからでも見えるので、離れていても合わせておく
            bool isSad = resident.IsWaiting;
            if (mark != null && mark.gameObject.activeSelf != isSad) mark.gameObject.SetActive(isSad);

            PlayerHitReceiver player = PlayerHitReceiver.Current;
            Vector3 toPlayer = player != null ? player.transform.position - transform.position : Vector3.positiveInfinity;
            float distance = toPlayer.magnitude;
            if (distance > activeDistance) return;

            float time = Time.unscaledTime * breathRate * Mathf.PI * 2f + phase;
            float breath = Mathf.Sin(time);
            body.localScale = new Vector3(1f - breath * breathSize * 0.4f, 1f + breath * breathSize, 1f - breath * breathSize * 0.4f);
            walk = Mathf.MoveTowards(walk, Pace > 0f ? 1f : 0f, Time.deltaTime * 5f);
            step += Pace / strideLength * Mathf.PI * Time.deltaTime;
            float stride = Mathf.Sin(step) * walk;
            body.localPosition = bodyRest + Vector3.up * (hop * hopHeight + Mathf.Abs(stride) * strideHeight);
            body.localRotation = bodyTurn * Quaternion.Euler(0f, 0f, stride * strideRoll);

            float wanted = 0f;
            if (distance < lookDistance)
            {
                wanted = Vector3.SignedAngle(transform.forward, new Vector3(toPlayer.x, 0f, toPlayer.z), Vector3.up);
                // 真後ろに回られたら、首を無理に回さず、前を向く
                wanted = Mathf.Abs(wanted) > 130f ? 0f : Mathf.Clamp(wanted, -lookAngle, lookAngle);
            }
            yaw = Mathf.MoveTowards(yaw, wanted, lookSpeed * Time.unscaledDeltaTime);
            float pitch = (isSad && distance > lookDistance ? sadAngle : isSad ? sadAngle * 0.4f : -2f) + breath * 0.8f;
            head.localRotation = headRest * Quaternion.Euler(pitch * (1f - cheer), yaw, Mathf.Sin(time * 0.5f) * 1.5f);

            float swing = Mathf.Sin(time * 0.5f + 1f) * armSwing + stride * strideSwing;
            leftArm.localRotation = leftRest * Quaternion.Euler(swing, 0f, -cheer * cheerAngle);
            rightArm.localRotation = rightRest * Quaternion.Euler(-swing, 0f, cheer * cheerAngle);

            if (mark == null || !isSad) return;
            mark.localPosition = markRest + Vector3.up * (Mathf.Sin(time * 1.3f) * 0.05f);
            mark.localRotation = Quaternion.Euler(0f, Time.unscaledTime * 45f, 0f);
        }
    }
}
