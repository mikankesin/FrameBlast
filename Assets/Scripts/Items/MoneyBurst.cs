using FrameBlast.Audio;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Items
{
    /// <summary>
    /// 飛び出すコイン。周りに散らばってから、1 枚ずつプレイヤーに吸い込まれる。
    /// 金額はコインに分けて持たせ、プレイヤーに届いた分から財布に入る。全部届くと消える。
    /// </summary>
    public class MoneyBurst : MonoBehaviour
    {
        /// <summary>コイン 1 枚の動き</summary>
        struct Coin
        {
            public Transform Body;
            public Vector3 Landing;
            public Vector3 SpinAxis;
            public int Value;
            public float LeaveTime;
            public bool Arrived;
        }

        [Tooltip("コインの見た目。金額が少ないときは、一部だけ使う")]
        [SerializeField] Transform[] coinBodies = new Transform[0];
        [Tooltip("コイン 1 枚分の金額の目安。この金額ごとに 1 枚増える")]
        [SerializeField, Min(1)] int valuePerCoin = 4;

        [Header("散らばる")]
        [SerializeField, Min(0.01f)] float scatterTime = 0.45f;
        [SerializeField, Min(0f)] float scatterRadius = 1.1f;
        [Tooltip("飛び上がる高さ（m）")]
        [SerializeField, Min(0f)] float scatterHeight = 1f;

        [Header("集まる")]
        [Tooltip("散らばってから、集まり始めるまでの時間（秒）")]
        [SerializeField, Min(0f)] float restTime = 0.25f;
        [Tooltip("次の 1 枚が動き出すまでの時間（秒）")]
        [SerializeField, Min(0f)] float interval = 0.05f;
        [Tooltip("プレイヤーに届くまでの時間（秒）")]
        [SerializeField, Min(0.01f)] float gatherTime = 0.35f;
        [Tooltip("回る速さ（度/秒）")]
        [SerializeField] float spinSpeed = 540f;

        [Header("音")]
        [Tooltip("コインが 1 枚届いた音")]
        [SerializeField] SoundData arriveSound;

        /// <summary>地面にめり込まないように浮かせる高さ（m）</summary>
        const float GroundOffset = 0.15f;

        Coin[] coins;
        int remaining;
        float time;
        PlayerHitReceiver player;
        PlayerWallet wallet;

        public void Play(int amount, float groundHeight, PlayerHitReceiver receiver, PlayerWallet destination)
        {
            player = receiver;
            wallet = destination;

            int count = Mathf.Clamp(Mathf.CeilToInt(amount / (float)valuePerCoin), 1, Mathf.Min(coinBodies.Length, Mathf.Max(1, amount)));
            coins = new Coin[count];
            remaining = count;
            float angle = Random.Range(0f, 360f);
            for (int i = 0; i < coinBodies.Length; i++)
            {
                bool used = i < count;
                coinBodies[i].gameObject.SetActive(used);
                if (!used) continue;

                Vector3 offset = Quaternion.Euler(0f, angle, 0f) * Vector3.forward * (scatterRadius * Random.Range(0.5f, 1f));
                angle += 137.5f;
                Vector3 landing = transform.position + offset;
                landing.y = groundHeight + GroundOffset;
                coins[i] = new Coin
                {
                    Body = coinBodies[i],
                    Landing = landing,
                    SpinAxis = Random.onUnitSphere,
                    // 割り切れない分は、先頭のコインから 1 ずつ足す
                    Value = amount / count + (i < amount % count ? 1 : 0),
                    LeaveTime = scatterTime + restTime + interval * i,
                };
                coinBodies[i].rotation = Random.rotationUniform;
            }
        }

        void Update()
        {
            if (coins == null) return;
            if (player == null || wallet == null)
            {
                Destroy(gameObject);
                return;
            }

            time += Time.deltaTime;
            for (int i = 0; i < coins.Length; i++) if (!coins[i].Arrived) Move(ref coins[i]);
            if (remaining == 0) Destroy(gameObject);
        }

        void Move(ref Coin coin)
        {
            coin.Body.Rotate(coin.SpinAxis, spinSpeed * Time.deltaTime, Space.World);
            if (time < coin.LeaveTime)
            {
                float t = Mathf.Clamp01(time / scatterTime);
                Vector3 arc = Vector3.up * (4f * scatterHeight * t * (1f - t));
                coin.Body.position = Vector3.Lerp(transform.position, coin.Landing, t) + arc;
                return;
            }

            // だんだん速く、動いているプレイヤーを追いかける
            float gather = (time - coin.LeaveTime) / gatherTime;
            coin.Body.position = Vector3.Lerp(coin.Landing, player.AimPoint, gather * gather);
            if (gather < 1f) return;

            coin.Arrived = true;
            coin.Body.gameObject.SetActive(false);
            remaining--;
            wallet.Add(coin.Value);
            SoundPlayer.Play(arriveSound);
        }
    }
}
