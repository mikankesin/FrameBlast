using System;
using UnityEditor;
using Object = UnityEngine.Object;

namespace FrameBlast.EditorTools
{
    /// <summary>表の 1 列。直せる項目か、見るだけの文字</summary>
    sealed class BalanceColumn
    {
        public string Title { get; }
        public float Width { get; }
        /// <summary>行から、直す項目を探す。その行になければ null</summary>
        public Func<BalanceRow, SerializedProperty> Find { get; private set; }
        /// <summary>見るだけの列の文字</summary>
        public Func<BalanceRow, string> Text { get; private set; }

        BalanceColumn(string title, float width)
        {
            Title = title;
            Width = width;
        }

        public static BalanceColumn Edit<T>(string title, string path, float width = 76f) where T : Object
        {
            return new BalanceColumn(title, width) { Find = row => row.Find<T>(path) };
        }

        public static BalanceColumn Edit(string title, Func<BalanceRow, SerializedProperty> find, float width = 76f)
        {
            return new BalanceColumn(title, width) { Find = find };
        }

        public static BalanceColumn Show(string title, Func<BalanceRow, string> text, float width = 76f)
        {
            return new BalanceColumn(title, width) { Text = text };
        }
    }
}
