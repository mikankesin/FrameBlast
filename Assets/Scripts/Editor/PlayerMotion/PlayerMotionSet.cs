using System;
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace FrameBlast.EditorTools
{
    /// <summary>
    /// 主人公の動き一そろい（Idle・Walk・Run・Sprint・Air・Slide・Down）。フォルダーに保存し、Player.controller に入れる。
    /// 作った動きも素材の一部なので、フォルダーは Git に入らない Assets/ThirdParty の中にする。
    /// </summary>
    class PlayerMotionSet
    {
        const string ControllerPath = "Assets/Art/Animations/Player.controller";

        static readonly string[] Steps = { "Idle", "Walk", "Run", "Sprint" };

        readonly string folder;

        public PlayerMotionSet(string folder)
        {
            this.folder = folder;
            if (Directory.Exists(folder)) return;
            Directory.CreateDirectory(folder);
            AssetDatabase.Refresh();
        }

        /// <summary>Idle・Walk・Run・Sprint の再生の速さ。足が地面をすべらないように合わせる</summary>
        public float[] Speeds { get; set; } = { 1f, 1f, 1f, 1f };

        public void Save(string name, BodyMotion motion, bool loop) => motion.Save(PathOf(name), loop);

        /// <summary>Player.controller の動きを、この一そろいに入れ替える</summary>
        public void Assign()
        {
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            foreach (ChildAnimatorState child in controller.layers[0].stateMachine.states)
            {
                AnimatorState state = child.state;
                switch (state.name)
                {
                    case "Locomotion": AssignSteps((BlendTree)state.motion); break;
                    case "Airborne": state.motion = Load("Air"); break;
                    case "Dodge": state.motion = Load("Slide"); break;
                    case "Down": state.motion = Load("Down"); break;
                }
                EditorUtility.SetDirty(state);
            }
            AssetDatabase.SaveAssets();
        }

        void AssignSteps(BlendTree tree)
        {
            ChildMotion[] children = tree.children;
            for (int i = 0; i < Steps.Length; i++)
            {
                children[i].motion = Load(Steps[i]);
                children[i].timeScale = Speeds[i];
            }
            tree.children = children;
            EditorUtility.SetDirty(tree);
        }

        AnimationClip Load(string name)
        {
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(PathOf(name));
            return clip != null ? clip : throw new InvalidOperationException($"動きがない：{PathOf(name)}");
        }

        string PathOf(string name) => $"{folder}Player{name}.anim";
    }
}
