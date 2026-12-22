using UnityEngine;

namespace FrameBlast.Items
{
    /// <summary>手に入れて持ち物に入るものの、共通の情報。素材・回復アイテム・カメラの部品・フレームが受け継ぐ</summary>
    public abstract class ItemData : ScriptableObject
    {
        [Tooltip("識別用の名前。セーブに残るので、一度決めたら変えない")]
        [SerializeField] string id;
        [Tooltip("画面に出す名前")]
        [SerializeField] string displayName;
        [Tooltip("持ち物画面に出す説明")]
        [SerializeField, TextArea(2, 4)] string description;
        [Tooltip("持ち物画面や、拾ったときに出す絵")]
        [SerializeField] Sprite icon;
        [Tooltip("珍しさ。落ちているときの光の色と、持ち物画面の色が変わる")]
        [SerializeField] ItemRarity rarity;

        public string Id => id;
        public string DisplayName => displayName;
        public string Description => description;
        public Sprite Icon => icon;
        public ItemRarity Rarity => rarity;
    }
}
