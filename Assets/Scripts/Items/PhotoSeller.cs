using System.Collections.Generic;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Items
{
    /// <summary>
    /// 手札の写真を売ってコインにする。値段は、被写体の値段 × 写りの良さ（0.5〜1.5 倍）。
    /// 写真は何枚でも撮れるので、同じ被写体を続けて売ると値段が下がり、時間がたつと戻る。
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PhotoAlbum), typeof(PlayerWallet))]
    public class PhotoSeller : MonoBehaviour
    {
        /// <summary>同じ被写体を、最近どれだけ売ったか</summary>
        class SoldRecord
        {
            /// <summary>updatedAt のときの枚数。時間がたつと減る</summary>
            public float count;
            public float updatedAt;
        }

        [Tooltip("写りの良さによる、値段の倍率（いちばん悪いとき、いちばん良いとき）")]
        [SerializeField] Vector2 qualityPriceRange = new Vector2(0.5f, 1.5f);

        [Header("続けて売ったとき")]
        [Tooltip("同じ被写体を 1 枚売るたびに下がる割合（0.1 = 1 割）")]
        [SerializeField, Range(0f, 1f)] float dropPerSale = 0.1f;
        [Tooltip("いちばん下がったときの割合（0.5 = 半額）")]
        [SerializeField, Range(0f, 1f)] float lowestRate = 0.5f;
        [Tooltip("1 枚分の値段が戻るまでの時間（秒）。メニューを開いている間は進まない")]
        [SerializeField, Min(1f)] float recoverTime = 60f;

        readonly Dictionary<SubjectData, SoldRecord> records = new Dictionary<SubjectData, SoldRecord>();
        PlayerWallet wallet;

        public PhotoAlbum Album { get; private set; }
        /// <summary>最近売った被写体（セーブ用）</summary>
        public IEnumerable<SubjectData> SoldSubjects => records.Keys;

        void Awake()
        {
            Album = GetComponent<PhotoAlbum>();
            wallet = GetComponent<PlayerWallet>();
        }

        public bool CanSell(Photo photo) => photo.Subject.SellPrice > 0;

        /// <summary>今売ったときの値段</summary>
        public int PriceOf(Photo photo)
        {
            if (!CanSell(photo)) return 0;
            return Mathf.Max(1, Mathf.RoundToInt(photo.Subject.SellPrice * photo.QualityScale(qualityPriceRange) * RateOf(photo.Subject)));
        }

        /// <summary>続けて売ったせいで下がっている割合。下がっていなければ 1</summary>
        public float RateOf(SubjectData subject) => Mathf.Max(lowestRate, 1f - dropPerSale * SoldCount(subject));

        /// <summary>手札の写真を売る。手札にない・売れない写真なら false</summary>
        public bool TrySell(Photo photo)
        {
            if (!CanSell(photo)) return false;
            int price = PriceOf(photo);
            if (!Album.Remove(photo)) return false;
            // 下がりきったあとも数え続けると、なかなか戻らなくなるので、下がりきる枚数で止める
            float limit = dropPerSale > 0f ? (1f - lowestRate) / dropPerSale : 0f;
            SetSoldCount(photo.Subject, Mathf.Min(limit, SoldCount(photo.Subject) + 1f));
            wallet.Add(price);
            return true;
        }

        /// <summary>最近売った枚数。時間がたつと 0 に戻っていく</summary>
        public float SoldCount(SubjectData subject)
        {
            if (!records.TryGetValue(subject, out SoldRecord record)) return 0f;
            return Mathf.Max(0f, record.count - (Time.time - record.updatedAt) / recoverTime);
        }

        /// <summary>最近売った枚数を決める（売ったとき・セーブから戻すとき）</summary>
        public void SetSoldCount(SubjectData subject, float count)
        {
            records[subject] = new SoldRecord { count = count, updatedAt = Time.time };
        }
    }
}
