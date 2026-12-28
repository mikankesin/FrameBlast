using FrameBlast.Gimmicks;
using UnityEngine;

namespace FrameBlast.Dungeons
{
    /// <summary>
    /// ワールドに置いて、ダンジョンをクリアしていたら入るスイッチ。クリアしたあとで変わるものにつなぐ。
    /// ワールドに戻ってきたとき、セーブ（GimmickSaver）が入れる。
    /// </summary>
    public class DungeonClearedSwitch : GimmickSwitch
    {
        [Tooltip("クリアしたかを見るダンジョンの、シーンの名前")]
        [SerializeField] string scene;

        public string Scene => scene;
    }
}
