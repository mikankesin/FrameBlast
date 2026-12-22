using System.Collections.Generic;
using UnityEngine;

namespace FrameBlast.Equipment
{
    /// <summary>
    /// カメラの部品（レンズ・フィルム・ストラップ）。
    /// 上がる能力と下がる能力を組み合わせて、遊び方に合わせて選べるようにする。
    /// </summary>
    [CreateAssetMenu(fileName = "CameraPart", menuName = "FrameBlast/カメラの部品")]
    public class CameraPartData : ScriptableObject
    {
        [Tooltip("識別用の名前。セーブに残るので、一度決めたら変えない")]
        [SerializeField] string id;
        [Tooltip("画面に出す名前")]
        [SerializeField] string displayName;
        [Tooltip("付ける場所")]
        [SerializeField] CameraPartSlot slot;
        [Tooltip("強化できる上限の Lv")]
        [SerializeField, Min(1)] int maxLevel = 3;
        [SerializeField] PartEffect[] effects = new PartEffect[0];

        public string Id => id;
        public string DisplayName => displayName;
        public CameraPartSlot Slot => slot;
        public int MaxLevel => maxLevel;
        public IReadOnlyList<PartEffect> Effects => effects;
    }
}
