using System;
using System.Linq;

namespace FrameBlast.EditorTools
{
    /// <summary>画面の枠に入る大きさ（全角の文字数と行数）。超えても動くので、知らせるだけに使う</summary>
    readonly struct TextLimit
    {
        public readonly int Characters;
        public readonly int Lines;

        public TextLimit(int characters, int lines)
        {
            Characters = characters;
            Lines = lines;
        }

        public bool Fits(string text) => LinesOf(text) <= Lines;

        /// <summary>折り返したときの行数</summary>
        public int LinesOf(string text)
        {
            int characters = Characters;
            return text.Split('\n').Sum(part => Math.Max(1, (int)Math.Ceiling(WidthOf(part) / characters)));
        }

        /// <summary>全角を 1、半角を 0.5 として数えた長さ</summary>
        static float WidthOf(string text) => text.Sum(letter => letter < 0x80 ? 0.5f : 1f);
    }
}
