using UnityEngine;

namespace FrameBlast.Story
{
    /// <summary>物語の場面を見せている間か。この間はメニューを開けない</summary>
    public static class Cutscene
    {
        public static bool InProgress { get; set; }

        // エディターで、前に再生したときの状態が残らないようにする
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() => InProgress = false;
    }
}
