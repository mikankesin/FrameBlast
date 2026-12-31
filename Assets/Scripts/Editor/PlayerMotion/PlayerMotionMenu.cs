using UnityEditor;
using UnityEngine;

namespace FrameBlast.EditorTools
{
    /// <summary>主人公の動きを、素材から作り直して入れ替えるメニュー（上のメニューの FrameBlast > 主人公の動き）</summary>
    static class PlayerMotionMenu
    {
        const string Root = "FrameBlast/主人公の動き/";

        [MenuItem(Root + "Mixamo の動きにする", priority = 40)]
        static void UseMixamo() => Use("Mixamo", MixamoPlayerMotion.Build());

        [MenuItem(Root + "RPG Animations Pack とユニティちゃんの動きにする", priority = 41)]
        static void UsePack() => Use("RPG Animations Pack とユニティちゃん", PackPlayerMotion.Build());

        static void Use(string source, PlayerMotionSet set)
        {
            set.Assign();
            Debug.Log($"[主人公の動き] 作り直して、Player.controller に入れた：{source}");
        }
    }
}
