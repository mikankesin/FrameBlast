using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace FrameBlast.EditorTools
{
    /// <summary>
    /// 遺跡番の動き（立つ・歩く・走る）を作り、RuinKeeper.controller に入れるメニュー。
    /// 主人公と同じ Mixamo の動きを使い、腕の振りだけを小さくする。荷物と上着のある大人なので、大きく振ると上着と重なる。
    /// </summary>
    static class KeeperMotion
    {
        const string ControllerPath = "Assets/Art/Animations/RuinKeeper.controller";
        const string Output = "Assets/ThirdParty/Mixamo/KeeperMotion/";

        /// <summary>腕を、立っているときの姿勢に近づける割合</summary>
        const float WalkArmCalm = 0.35f;
        const float RunArmCalm = 0.6f;

        [MenuItem("FrameBlast/遺跡番の動きを作り直す", priority = 42)]
        static void Build()
        {
            if (!Directory.Exists(Output))
            {
                Directory.CreateDirectory(Output);
                AssetDatabase.Refresh();
            }
            BodyMotion idle = MixamoPlayerMotion.Idle();
            BodyMotion still = idle.StillAt(0f, idle);
            idle.Save(PathOf("Idle"), true);
            MixamoPlayerMotion.Walk().WithArmsOf(still, WalkArmCalm).Save(PathOf("Walk"), true);
            MixamoPlayerMotion.Run().WithArmsOf(still, RunArmCalm).Save(PathOf("Run"), true);
            Assign("Idle", "Walk", "Run");
            Debug.Log("[遺跡番の動き] 作り直して、RuinKeeper.controller に入れた");
        }

        static void Assign(params string[] steps)
        {
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            var tree = (BlendTree)controller.layers[0].stateMachine.defaultState.motion;
            ChildMotion[] children = tree.children;
            for (int i = 0; i < steps.Length; i++) children[i].motion = AssetDatabase.LoadAssetAtPath<AnimationClip>(PathOf(steps[i]));
            tree.children = children;
            EditorUtility.SetDirty(tree);
            AssetDatabase.SaveAssets();
        }

        static string PathOf(string name) => $"{Output}Keeper{name}.anim";
    }
}
