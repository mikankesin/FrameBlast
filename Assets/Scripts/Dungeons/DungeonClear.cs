using System.Collections;
using FrameBlast.Abilities;
using FrameBlast.Gimmicks;
using FrameBlast.Saving;
using UnityEngine;

namespace FrameBlast.Dungeons
{
    /// <summary>ダンジョンのクリア。スイッチ（ヌシを倒すと入る BossSwitch など）が入ると、借りていた能力が自分のものになり、クリアしたことがセーブに残る</summary>
    public class DungeonClear : MonoBehaviour
    {
        [Tooltip("入ったら、クリアになるスイッチ")]
        [SerializeField] GimmickSwitch goal;
        [Tooltip("クリアしてから、能力を渡すまでの時間（秒）。ヌシが倒れるところを見せる")]
        [SerializeField, Min(0f)] float delay = 3f;

        void OnEnable() => goal.Changed += OnGoalChanged;

        void OnDisable() => goal.Changed -= OnGoalChanged;

        void OnGoalChanged(GimmickSwitch goalSwitch)
        {
            if (goalSwitch.IsOn) StartCoroutine(Clear());
        }

        IEnumerator Clear()
        {
            // クリアしたことは、待たずに残す
            if (GameSaver.Current != null) GameSaver.Current.MarkCleared();
            yield return new WaitForSeconds(delay);
            if (PlayerAbilities.Current != null) PlayerAbilities.Current.KeepBorrowed();
        }
    }
}
