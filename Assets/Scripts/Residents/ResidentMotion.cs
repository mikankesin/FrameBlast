using DG.Tweening;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Residents
{
    /// <summary>
    /// 住人のしぐさ。モデルの立ち姿に、息と体のゆれを足し、近くに来た人の方へ顔を向ける。
    /// 写真を待っている間はうつむきがちで、頭の上に印が出る。受け取ると、跳ねて喜び、そのあとは顔を上げている。
    /// 歩く住人は Animator を持ち、立ち姿と歩きはそちらで動く。顔の向きだけ、ここで上から足す。
    /// </summary>
    [RequireComponent(typeof(Resident))]
    public class ResidentMotion : MonoBehaviour
    {
        static readonly int SpeedId = Animator.StringToHash("Speed");

        [Header("体")]
        [Tooltip("モデル全体。喜んで跳ねるときに上がる")]
        [SerializeField] Transform body;
        [SerializeField] Transform spine;
        [SerializeField] Transform chest;
        [SerializeField] Transform neck;
        [SerializeField] Transform head;
        [Tooltip("歩く住人だけに付ける。なければ、モデルの立ち姿のまま動く")]
        [SerializeField] Animator animator;
        [Tooltip("写真を待っている間だけ出す、頭の上の印")]
        [SerializeField] Transform mark;

        [Header("しぐさ")]
        [Tooltip("息をする速さ（1 秒あたりの回数）")]
        [SerializeField, Min(0f)] float breathRate = 0.28f;
        [Tooltip("息をするときの、胸の動き（度）")]
        [SerializeField, Range(0f, 5f)] float breathAngle = 0.9f;
        [Tooltip("立っているときの、体のゆれ（度）")]
        [SerializeField, Range(0f, 5f)] float swayAngle = 0.7f;
        [Tooltip("この距離まで来た人の方を見る（m）")]
        [SerializeField, Min(0f)] float lookDistance = 7f;
        [Tooltip("首を回せる角度（左右、度）")]
        [SerializeField, Range(0f, 90f)] float lookAngle = 50f;
        [Tooltip("首の付け根が受け持つ割合。残りは頭が回る")]
        [SerializeField, Range(0f, 1f)] float neckShare = 0.35f;
        [SerializeField, Min(0f)] float lookSpeed = 110f;
        [Tooltip("写真を待っている間に、うつむく角度（度）")]
        [SerializeField, Range(0f, 40f)] float sadAngle = 13f;
        [Tooltip("これより遠いときは、動きを休む（m）")]
        [SerializeField, Min(1f)] float activeDistance = 45f;

        [Header("歩く")]
        [Tooltip("歩く速さが変わるときの、なじむ速さ（1 秒あたり m/秒）")]
        [SerializeField, Min(0.1f)] float paceChange = 9f;

        [Header("喜ぶ")]
        [SerializeField, Min(0f)] float hopHeight = 0.16f;
        [SerializeField, Min(0.05f)] float hopTime = 0.38f;
        [SerializeField, Min(1)] int hopCount = 2;
        [Tooltip("喜んで顔を上げる角度（度）")]
        [SerializeField, Range(0f, 40f)] float cheerAngle = 10f;

        Resident resident;
        Quaternion spineRest;
        Quaternion chestRest;
        Quaternion neckRest;
        Quaternion headRest;
        Vector3 bodyRest;
        Vector3 markRest;
        float phase;
        float yaw;
        float cheer;
        float hop;
        float speed;

        /// <summary>歩いている速さ（m/秒）。止まっていれば 0</summary>
        public float Pace { get; set; }

        void Awake()
        {
            resident = GetComponent<Resident>();
            spineRest = spine.localRotation;
            chestRest = chest.localRotation;
            neckRest = neck.localRotation;
            headRest = head.localRotation;
            bodyRest = body.localPosition;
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
                .AppendInterval(0.6f)
                .Append(DOTween.To(() => cheer, value => cheer = value, 0f, 0.5f));
        }

        // Animator がこのあとに姿勢を決めるので、速さは先に渡しておく
        void Update()
        {
            if (animator == null) return;
            speed = Mathf.MoveTowards(speed, Pace, paceChange * Time.deltaTime);
            animator.SetFloat(SpeedId, speed);
        }

        // Animator が決めた姿勢に、顔の向きを足す
        void LateUpdate()
        {
            // 目印は遠くからでも見えるので、離れていても合わせておく
            bool isSad = resident.IsWaiting;
            if (mark != null && mark.gameObject.activeSelf != isSad) mark.gameObject.SetActive(isSad);

            PlayerHitReceiver player = PlayerHitReceiver.Current;
            Vector3 toPlayer = player != null ? player.transform.position - transform.position : Vector3.positiveInfinity;
            float distance = toPlayer.magnitude;
            bool isActive = distance <= activeDistance;
            if (animator != null && animator.enabled != isActive) animator.enabled = isActive;
            if (!isActive) return;

            float time = Time.unscaledTime * breathRate * Mathf.PI * 2f + phase;
            body.localPosition = bodyRest + Vector3.up * (hop * hopHeight);
            if (animator == null) Stand(time);
            Look(toPlayer, distance, isSad, time);

            if (mark == null || !isSad) return;
            mark.localPosition = markRest + Vector3.up * (Mathf.Sin(time * 1.3f) * 0.05f);
            mark.localRotation = Quaternion.Euler(0f, Time.unscaledTime * 45f, 0f);
        }

        /// <summary>モデルの立ち姿に戻してから、息と体のゆれを足す</summary>
        void Stand(float time)
        {
            spine.localRotation = spineRest;
            chest.localRotation = chestRest;
            neck.localRotation = neckRest;
            head.localRotation = headRest;
            float breath = Mathf.Sin(time) * breathAngle;
            Turn(spine, Quaternion.Euler(0f, 0f, Mathf.Sin(time * 0.37f) * swayAngle));
            Turn(chest, Quaternion.Euler(-breath, 0f, 0f));
            // 胸が動いた分を首で戻して、頭は落ち着かせる
            Turn(neck, Quaternion.Euler(breath * 0.7f, 0f, 0f));
        }

        void Look(Vector3 toPlayer, float distance, bool isSad, float time)
        {
            float wanted = 0f;
            // 歩いている間は、行く先を見る
            if (distance < lookDistance && Pace <= 0f)
            {
                wanted = Vector3.SignedAngle(transform.forward, new Vector3(toPlayer.x, 0f, toPlayer.z), Vector3.up);
                // 真後ろに回られたら、首を無理に回さず、前を向く
                wanted = Mathf.Abs(wanted) > 130f ? 0f : Mathf.Clamp(wanted, -lookAngle, lookAngle);
            }
            yaw = Mathf.MoveTowards(yaw, wanted, lookSpeed * Time.unscaledDeltaTime);
            float pitch = !isSad ? 0f : distance > lookDistance ? sadAngle : sadAngle * 0.4f;
            pitch = Mathf.Lerp(pitch, -cheerAngle, cheer);
            Turn(neck, Quaternion.Euler(pitch * neckShare, yaw * neckShare, 0f));
            Turn(head, Quaternion.Euler(pitch * (1f - neckShare), yaw * (1f - neckShare), Mathf.Sin(time * 0.5f) * 1.2f));
        }

        /// <summary>骨の向きによらず、住人から見た向き（右・上・前）で回す</summary>
        void Turn(Transform bone, Quaternion turn)
        {
            Quaternion facing = transform.rotation;
            bone.rotation = facing * turn * Quaternion.Inverse(facing) * bone.rotation;
        }
    }
}
