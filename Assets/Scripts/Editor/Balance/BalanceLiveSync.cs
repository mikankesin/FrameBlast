using System;
using System.Collections.Generic;
using FrameBlast.Combat;
using FrameBlast.Enemies;
using FrameBlast.Player;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace FrameBlast.EditorTools
{
    /// <summary>
    /// 再生中に、プレハブの数字を変えたとき、もう出ている敵とプレイヤーにも同じ数字を入れる。
    /// データ（ScriptableObject）はゲームと同じものを見ているので、何もしなくても反映される。
    /// </summary>
    static class BalanceLiveSync
    {
        public static void Apply(Object source, IReadOnlyList<string> paths)
        {
            if (!EditorApplication.isPlaying || !(source is Component component)) return;
            Transform root = component.transform.root;
            int index = Array.IndexOf(root.GetComponentsInChildren(component.GetType(), true), component);
            using SerializedObject from = new SerializedObject(component);

            foreach (GameObject copy in FindCopies(root.gameObject))
            {
                Component[] found = copy.GetComponentsInChildren(component.GetType(), true);
                if (index >= 0 && index < found.Length) Copy(from, found[index], paths);
            }
        }

        /// <summary>同じプレハブから出したもの</summary>
        static IEnumerable<GameObject> FindCopies(GameObject prefab)
        {
            if (prefab.TryGetComponent(out EnemyBrain enemy))
            {
                foreach (EnemyBrain live in Object.FindObjectsByType<EnemyBrain>(FindObjectsSortMode.None))
                    if (live.Data == enemy.Data) yield return live.gameObject;
                yield break;
            }

            PlayerMovement player = prefab.GetComponentInChildren<PlayerMovement>(true);
            if (player == null) yield break;
            foreach (PlayerMovement live in Object.FindObjectsByType<PlayerMovement>(FindObjectsSortMode.None))
                yield return RigOf(live.transform, player.transform);
        }

        /// <summary>プレハブと同じ深さまで親をたどって、プレハブの一番上にあたるものを返す</summary>
        static GameObject RigOf(Transform live, Transform inPrefab)
        {
            while (inPrefab.parent != null && live.parent != null)
            {
                live = live.parent;
                inPrefab = inPrefab.parent;
            }
            return live.gameObject;
        }

        static void Copy(SerializedObject from, Component to, IReadOnlyList<string> paths)
        {
            // 最大の体力を変えても、減っている割合はそのままにする
            Health health = to as Health;
            float ratio = health != null ? health.Ratio : 0f;

            using SerializedObject serialized = new SerializedObject(to);
            foreach (string path in paths)
            {
                SerializedProperty property = from.FindProperty(path);
                if (property != null) serialized.CopyFromSerializedProperty(property);
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
            if (health != null) health.RestoreTo(ratio * health.Max);
        }
    }
}
