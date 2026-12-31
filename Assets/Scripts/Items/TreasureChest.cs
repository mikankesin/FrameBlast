using System.Collections;
using DG.Tweening;
using FrameBlast.Audio;
using FrameBlast.Facilities;
using UnityEngine;

namespace FrameBlast.Items
{
    /// <summary>
    /// 開けると、ふたが開いて、中の品物が飛び出す宝箱。
    /// 中身は、同じ親の下に置いた ItemPickup。置いた場所に落ちる。シーンでは消しておく（開けるまで、見えないし拾えない）。
    /// 中身を 1 つでも拾ってあれば、始めから開いている。開けただけで拾わずに終えたら、次はまた閉まっている（中身は減らない）。
    /// </summary>
    public class TreasureChest : Facility
    {
        [Header("宝箱")]
        [Tooltip("ふた。付け根を中心に回る")]
        [SerializeField] Transform lid;
        [Tooltip("開いたときの、ふたの向き（度）")]
        [SerializeField] Vector3 openAngles = new Vector3(0f, 0f, 105f);
        [SerializeField, Min(0.05f)] float openTime = 0.6f;
        [Tooltip("中身が飛び出すところ")]
        [SerializeField] Transform mouth;
        [Tooltip("開け始めてから、最初の品物が出るまでの時間（秒）")]
        [SerializeField, Min(0f)] float firstItemDelay = 0.35f;
        [Tooltip("次の品物が出るまでの時間（秒）")]
        [SerializeField, Min(0f)] float itemInterval = 0.12f;
        [SerializeField] SoundData openSound;

        ItemPickup[] items;

        // セーブから戻したあとに調べる（GameSaver は、ほかの Start より先に動く）
        void Start()
        {
            items = transform.parent.GetComponentsInChildren<ItemPickup>(true);
            if (!IsAnyTaken())
            {
                foreach (ItemPickup item in items) item.gameObject.SetActive(false);
                return;
            }
            foreach (ItemPickup item in items) if (!item.IsTaken) item.gameObject.SetActive(true);
            lid.localEulerAngles = openAngles;
            enabled = false;
        }

        void OnDestroy() => lid.DOKill();

        bool IsAnyTaken()
        {
            foreach (ItemPickup item in items) if (item.IsTaken) return true;
            return false;
        }

        /// <summary>開ける。もう使えなくなる</summary>
        public override void Use()
        {
            enabled = false;
            SoundPlayer.PlayAt(openSound, transform.position);
            lid.DOLocalRotate(openAngles, openTime).SetEase(Ease.OutBack);
            StartCoroutine(PopOutItems());
        }

        IEnumerator PopOutItems()
        {
            yield return new WaitForSeconds(firstItemDelay);
            foreach (ItemPickup item in items)
            {
                item.PopOut(mouth.position);
                yield return new WaitForSeconds(itemInterval);
            }
        }
    }
}
