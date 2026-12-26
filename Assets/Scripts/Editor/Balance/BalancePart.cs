using System;
using UnityEditor;
using Object = UnityEngine.Object;

namespace FrameBlast.EditorTools
{
    /// <summary>数字の置き場所 1 つ（データか、プレハブに付いている部品）</summary>
    sealed class BalancePart
    {
        readonly string[] paths;
        SerializedObject serialized;

        public string Title { get; }
        public Object Target { get; }
        /// <summary>並びの 1 件だけを見せるときの、その件の場所</summary>
        public string Root => paths.Length > 0 ? paths[0] : "";
        /// <summary>いつも今の値が読める</summary>
        public SerializedObject Serialized
        {
            get
            {
                if (serialized == null) serialized = new SerializedObject(Target);
                else serialized.UpdateIfRequiredOrScript();
                return serialized;
            }
        }

        public BalancePart(string title, Object target, string[] paths)
        {
            Title = title;
            Target = target;
            this.paths = paths;
        }

        /// <summary>項目が並びの何番目か。「2-1. 」のように返す。並びの中でなければ空。1 件だけを見せる行では、その件の番号は省く</summary>
        public string NumberOf(string path)
        {
            if (paths.Length == 1 && paths[0].EndsWith("]", StringComparison.Ordinal)) path = path.Substring(paths[0].Length);
            string text = "";
            foreach (string piece in path.Split('['))
            {
                int end = piece.IndexOf(']');
                if (end > 0 && int.TryParse(piece.Substring(0, end), out int index)) text += (text.Length > 0 ? "-" : "") + (index + 1);
            }
            return text.Length > 0 ? text + ". " : "";
        }

        /// <summary>この項目を見せるか（見せる項目を決めていなければ、全部見せる）</summary>
        public bool Shows(string path)
        {
            return paths.Length == 0 || Array.Exists(paths, shown => path == shown || path.StartsWith(shown + ".", StringComparison.Ordinal));
        }
    }
}
