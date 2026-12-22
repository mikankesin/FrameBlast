using UnityEngine;

namespace FrameBlast.Core
{
    /// <summary>ゲームを終わらせる。エディターでは再生を止める</summary>
    public static class GameExit
    {
        public static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
