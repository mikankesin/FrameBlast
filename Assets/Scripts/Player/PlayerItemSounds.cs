using FrameBlast.Audio;
using FrameBlast.Items;
using UnityEngine;

namespace FrameBlast.Player
{
    /// <summary>アイテムを拾った音・回復アイテムを使った音と、構えているときにアイテムへ照準が合った音</summary>
    [RequireComponent(typeof(ItemCollector), typeof(ItemLockOn), typeof(HealingItemUser))]
    public class PlayerItemSounds : MonoBehaviour
    {
        [SerializeField] SoundData pickUp;
        [Tooltip("rareFrom 以上の珍しさのものを拾った")]
        [SerializeField] SoundData pickUpRare;
        [SerializeField] ItemRarity rareFrom = ItemRarity.Rare;
        [Tooltip("アイテムに照準が合った")]
        [SerializeField] SoundData lockOn;
        [Tooltip("回復アイテムを使った")]
        [SerializeField] SoundData heal;
        [Tooltip("回復アイテムを使えなかった（持っていない・満タン）")]
        [SerializeField] SoundData cannotHeal;

        ItemCollector collector;
        ItemLockOn itemLockOn;
        HealingItemUser healing;
        int lockedCount;

        void Awake()
        {
            collector = GetComponent<ItemCollector>();
            itemLockOn = GetComponent<ItemLockOn>();
            healing = GetComponent<HealingItemUser>();
        }

        void OnEnable()
        {
            collector.Collected += OnCollected;
            healing.Tried += OnHealingTried;
        }

        void OnDisable()
        {
            collector.Collected -= OnCollected;
            healing.Tried -= OnHealingTried;
        }

        void OnCollected(ItemData item, int count) => SoundPlayer.Play(item.Rarity >= rareFrom ? pickUpRare : pickUp);

        void OnHealingTried(HealingResult result)
        {
            if (result == HealingResult.Ok) SoundPlayer.Play(heal);
            else if (result != HealingResult.NotNow) SoundPlayer.Play(cannotHeal);
        }

        void Update()
        {
            int count = itemLockOn.Locked.Count;
            if (count > lockedCount) SoundPlayer.Play(lockOn);
            lockedCount = count;
        }
    }
}
