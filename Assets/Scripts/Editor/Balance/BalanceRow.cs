using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace FrameBlast.EditorTools
{
    /// <summary>表の 1 行（敵 1 種類・反応 1 つなど）。数字の置き場所が分かれていても、1 行にまとめて見せる</summary>
    sealed class BalanceRow
    {
        readonly List<BalancePart> parts = new List<BalancePart>();

        public string Name { get; }
        /// <summary>「データを選ぶ」で選ぶもの</summary>
        public Object Asset { get; }
        public IReadOnlyList<BalancePart> Parts => parts;

        public BalanceRow(string name, Object asset)
        {
            Name = name;
            Asset = asset;
        }

        /// <summary>数字の置き場所を足す。paths を渡すと、その項目だけを見せる</summary>
        public BalanceRow Add(string title, Object target, params string[] paths)
        {
            if (target != null && !parts.Exists(part => part.Target == target)) parts.Add(new BalancePart(title, target, paths));
            return this;
        }

        /// <summary>T の中の path の項目。なければ null</summary>
        public SerializedProperty Find<T>(string path) where T : Object
        {
            foreach (BalancePart part in parts)
            {
                if (part.Target is T && part.Serialized.FindProperty(path) is SerializedProperty property) return property;
            }
            return null;
        }
    }
}
