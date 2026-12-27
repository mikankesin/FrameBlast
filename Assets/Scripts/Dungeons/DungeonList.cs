using System;
using System.Collections.Generic;
using UnityEngine;

namespace FrameBlast.Dungeons
{
    /// <summary>ダンジョンの一覧。入口（DungeonGate）で、ここから 1 つ選んで入る。どれも、出るとワールドに戻る</summary>
    [CreateAssetMenu(fileName = "DungeonList", menuName = "FrameBlast/ダンジョンの一覧")]
    public class DungeonList : ScriptableObject
    {
        [SerializeField] DungeonStage[] stages = new DungeonStage[0];
        [Tooltip("ダンジョンを出たときに戻るシーン")]
        [SerializeField] string worldScene = "World";

        public IReadOnlyList<DungeonStage> Stages => stages;
        public string WorldScene => worldScene;

        /// <summary>scene のダンジョン。一覧に入っていなければ null</summary>
        public DungeonStage Find(string scene) => Array.Find(stages, stage => stage.Scene == scene);
    }
}
