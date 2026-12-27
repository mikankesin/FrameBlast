using UnityEngine;
using FrameBlast.Audio;
using FrameBlast.Facilities;
using FrameBlast.Player;

namespace FrameBlast.Items
{
    /// <summary>
    /// 何度でも開けられる補充の箱。持っている数が決まった数より少なければ、そこまで足す。
    /// 使い切っても先へ進めるように、ダンジョンで必要なものを入れておく。
    /// </summary>
    public class SupplyBox : Facility
    {
        [Header("補充")]
        [SerializeField] StackableItemData item;
        [Tooltip("持っている数を、ここまで増やす")]
        [SerializeField, Min(1)] int fillCount = 3;
        [SerializeField] SoundData takeSound;
        [Tooltip("もう十分に持っているときの音")]
        [SerializeField] SoundData fullSound;

        public override void Use()
        {
            GameObject player = PlayerHitReceiver.Current.gameObject;
            PlayerInventory inventory = player.GetComponent<PlayerInventory>();
            int missing = fillCount - inventory.CountOf(item);
            SoundPlayer.PlayAt(missing > 0 ? takeSound : fullSound, transform.position);
            if (missing > 0) player.GetComponent<ItemCollector>().Receive(item, missing);
        }
    }
}
