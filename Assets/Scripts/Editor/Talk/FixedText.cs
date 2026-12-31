using UnityEngine;

namespace FrameBlast.EditorTools
{
    /// <summary>行の数を変えられない文 1 つ。どのデータの、どの項目に入れるか</summary>
    sealed class FixedText
    {
        public Object Target { get; }
        /// <summary>データの中の場所。例：steps.Array.data[0].text</summary>
        public string Path { get; }
        /// <summary>空にしてよいか</summary>
        public bool CanBeEmpty { get; }
        public TextLimit Limit { get; }

        public FixedText(Object target, string path, bool canBeEmpty, TextLimit limit)
        {
            Target = target;
            Path = path;
            CanBeEmpty = canBeEmpty;
            Limit = limit;
        }
    }
}
