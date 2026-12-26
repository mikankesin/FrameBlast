using UnityEngine;

namespace FrameBlast.Abilities
{
    /// <summary>
    /// ダンジョンで手に入る、カメラの能力 1 つ分。手に入れるまで、その能力がいる仕掛けは反応しない。
    /// 仕掛けの側が「必要な能力」にこれを指定する（PlayerAbilities.Allows で確かめる）。
    /// </summary>
    [CreateAssetMenu(fileName = "Ability", menuName = "FrameBlast/カメラの能力")]
    public class CameraAbilityData : ScriptableObject
    {
        [Tooltip("識別用の名前。セーブに残るので、一度決めたら変えない")]
        [SerializeField] string id;
        [Tooltip("画面に出す名前")]
        [SerializeField] string displayName;
        [Tooltip("何ができるか。短く")]
        [SerializeField] string summary;
        [Tooltip("使い方の説明")]
        [SerializeField, TextArea(2, 4)] string description;
        [Tooltip("手に入れたときの画面に出す写真")]
        [SerializeField] Sprite picture;

        public string Id => id;
        public string DisplayName => displayName;
        public string Summary => summary;
        public string Description => description;
        public Sprite Picture => picture;
    }
}
