using System.Collections;
using System.Collections.Generic;
using FrameBlast.Audio;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Items
{
    /// <summary>
    /// 地面に落ちているアイテム。近づいて拾うか、写真に収めると手に入る（ItemCollector・ItemLockOn）。
    /// 拾うと、光がプレイヤーに吸い込まれて消える。respawnDelay が 0 でなければ、しばらくするとまた落ちている。
    /// 宝箱の中身は、消しておいて、開いたときに PopOut で出す（TreasureChest）。
    /// 敵の落とし物は Drop で出す。飛び出して地面に落ちたら拾えるようになり、長く拾わないと消える。
    /// </summary>
    public class ItemPickup : MonoBehaviour
    {
        static readonly List<ItemPickup> active = new List<ItemPickup>();

        /// <summary>今、拾えるアイテムの一覧</summary>
        public static IReadOnlyList<ItemPickup> Active => active;

        [SerializeField] ItemData item;
        [SerializeField, Min(1)] int count = 1;

        [Header("見た目")]
        [SerializeField] ItemGlow glow;
        [Tooltip("光の中心の高さ（m）。写真のロックオンも、ここに付く")]
        [SerializeField, Min(0f)] float centerHeight = 0.4f;
        [Tooltip("拾ったとき、光がプレイヤーに届くまでの時間（秒）")]
        [SerializeField, Min(0.01f)] float flyTime = 0.35f;

        [Header("飛び出すとき（敵の落とし物・宝箱の中身）")]
        [Tooltip("飛び出してから地面に落ちるまでの時間（秒）")]
        [SerializeField, Min(0.01f)] float tossTime = 0.5f;
        [Tooltip("飛び上がる高さ（m）")]
        [SerializeField, Min(0f)] float tossHeight = 1.2f;
        [Tooltip("敵の落とし物が、拾わないと消えるまでの時間（秒）")]
        [SerializeField, Min(1f)] float dropLifetime = 180f;

        [Tooltip("地面に落ちた音")]
        [SerializeField] SoundData dropSound;

        [Header("また落ちるまで")]
        [Tooltip("拾ってから、また落ちているようになるまでの時間（秒）。0 なら 1 回だけ")]
        [SerializeField, Min(0f)] float respawnDelay = 300f;
        [Tooltip("プレイヤーがこの距離より近い間は、出さずに待つ（m）")]
        [SerializeField, Min(0f)] float minPlayerDistance = 25f;

        bool isDropped;
        float returnTime;

        /// <summary>敵の落とし物か</summary>
        public bool IsDropped => isDropped;
        /// <summary>拾われて、今は落ちていないか</summary>
        public bool IsTaken { get; private set; }
        /// <summary>また落ちるまでの残り時間（秒）。もう落ちないならマイナス</summary>
        public float WaitLeft => float.IsPositiveInfinity(returnTime) ? -1f : Mathf.Max(0f, returnTime - Time.time);

        public ItemData Item => item;
        public int Count => count;
        public Vector3 Center => transform.position + Vector3.up * centerHeight;

        void OnEnable()
        {
            Appear();
        }

        void OnDisable()
        {
            active.Remove(this);
        }

        void Appear()
        {
            if (item == null) return;
            IsTaken = false;
            glow.gameObject.SetActive(true);
            glow.Show(item.Rarity.Color(), centerHeight);
            if (!active.Contains(this)) active.Add(this);
        }

        /// <summary>敵の落とし物にする。from から飛び出して、今の位置に落ちる</summary>
        public void Drop(ItemData dropped, Vector3 from)
        {
            item = dropped;
            count = 1;
            isDropped = true;
            active.Remove(this);
            glow.Show(item.Rarity.Color(), centerHeight);
            StartCoroutine(TossAndExpire(from));
        }

        /// <summary>宝箱の中身を出す。from から飛び出して、置いてある場所に落ちたら拾えるようになる</summary>
        public void PopOut(Vector3 from)
        {
            gameObject.SetActive(true);
            active.Remove(this);
            StartCoroutine(Toss(from));
        }

        IEnumerator TossAndExpire(Vector3 from)
        {
            yield return Toss(from);
            yield return new WaitForSeconds(dropLifetime);
            // もう拾われていたら、吸い込まれたあとに自分で消える
            if (active.Remove(this)) Destroy(gameObject);
        }

        IEnumerator Toss(Vector3 from)
        {
            for (float t = 0f; t < 1f; t += Time.deltaTime / tossTime)
            {
                Vector3 arc = Vector3.up * (4f * tossHeight * t * (1f - t));
                glow.Fly(Vector3.Lerp(from, Center, t) + arc, 1f);
                yield return null;
            }
            Appear();
            SoundPlayer.PlayAt(dropSound, transform.position);
        }

        /// <summary>拾われる。すぐに一覧から外れ、光が collector の胸のあたりへ飛んでいく</summary>
        public void Collect(Transform collector)
        {
            if (!active.Remove(this)) return;
            IsTaken = true;
            returnTime = respawnDelay > 0f ? Time.time + flyTime + respawnDelay : float.PositiveInfinity;
            StartCoroutine(FlyAndWait(collector));
        }

        /// <summary>セーブしてあった「拾ったあと」の状態に戻す。waitLeft は WaitLeft の値</summary>
        public void RestoreTaken(float waitLeft)
        {
            active.Remove(this);
            IsTaken = true;
            returnTime = waitLeft < 0f ? float.PositiveInfinity : Time.time + waitLeft;
            glow.gameObject.SetActive(false);
            if (waitLeft < 0f) gameObject.SetActive(false);
            else StartCoroutine(WaitAndAppear());
        }

        IEnumerator FlyAndWait(Transform collector)
        {
            Vector3 start = Center;
            for (float t = 0f; t < 1f && collector != null; t += Time.deltaTime / flyTime)
            {
                Vector3 target = collector.position + Vector3.up * 1.1f;
                Vector3 position = Vector3.Lerp(start, target, t * t) + Vector3.up * (Mathf.Sin(t * Mathf.PI) * 0.35f);
                glow.Fly(position, 1f - t);
                yield return null;
            }
            glow.gameObject.SetActive(false);

            if (isDropped)
            {
                Destroy(gameObject);
                yield break;
            }
            if (float.IsPositiveInfinity(returnTime))
            {
                gameObject.SetActive(false);
                yield break;
            }
            yield return WaitAndAppear();
        }

        IEnumerator WaitAndAppear()
        {
            yield return new WaitForSeconds(WaitLeft);
            while (IsPlayerNear()) yield return new WaitForSeconds(1f);
            Appear();
        }

        bool IsPlayerNear()
        {
            PlayerHitReceiver player = PlayerHitReceiver.Current;
            return player != null && Vector3.Distance(player.transform.position, transform.position) < minPlayerDistance;
        }

        void OnDrawGizmos()
        {
            Gizmos.color = item != null ? item.Rarity.Color() : Color.magenta;
            Gizmos.DrawSphere(Center, 0.2f);
        }
    }
}
