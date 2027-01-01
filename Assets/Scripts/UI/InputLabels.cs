using System;
using UnityEngine.InputSystem;

namespace FrameBlast.UI
{
    /// <summary>画面に出す、ボタンの名前。キーボードとマウスの割り当てから作る</summary>
    public static class InputLabels
    {
        const string WheelLabel = "ホイール";

        public static string Of(InputAction action)
        {
            // ホイールでも数字キーでもできる操作は、ホイールのほうを案内する
            foreach (InputBinding binding in action.bindings)
            {
                if (!binding.isPartOfComposite && IsWheel(binding.effectivePath)) return WheelLabel;
            }
            for (int i = 0; i < action.bindings.Count; i++)
            {
                InputBinding binding = action.bindings[i];
                if (binding.isComposite)
                {
                    string keys = Composite(action, i);
                    if (keys != "") return keys;
                    continue;
                }
                if (binding.isPartOfComposite) continue;
                string label = Of(binding.effectivePath);
                if (label != "") return label;
            }
            return action.name;
        }

        /// <summary>文の中に入れるときの形。英数字のキーは、後ろの文字との間を少しあける</summary>
        public static string InText(InputAction action)
        {
            string label = Of(action);
            return label != "" && label[label.Length - 1] < 128 ? label + " " : label;
        }

        static bool IsWheel(string path) => path.StartsWith("<Mouse>/scroll", StringComparison.Ordinal);

        /// <summary>上下左右や、上げる・下げるのように、いくつかのキーで 1 つの操作になっているもの。例：WASD、Q・E</summary>
        static string Composite(InputAction action, int index)
        {
            string up = "", left = "", down = "", right = "", negative = "", positive = "";
            for (int i = index + 1; i < action.bindings.Count && action.bindings[i].isPartOfComposite; i++)
            {
                InputBinding part = action.bindings[i];
                string key = Of(part.effectivePath);
                if (part.name == "up" && up == "") up = key;
                else if (part.name == "left" && left == "") left = key;
                else if (part.name == "down" && down == "") down = key;
                else if (part.name == "right" && right == "") right = key;
                else if (part.name == "negative" && negative == "") negative = key;
                else if (part.name == "positive" && positive == "") positive = key;
            }
            if (negative != "" && positive != "") return negative + "・" + positive;
            return up + left + down + right;
        }

        /// <summary>キーボードとマウス以外なら空</summary>
        static string Of(string path)
        {
            switch (path)
            {
                case "<Mouse>/leftButton": return "左クリック";
                case "<Mouse>/rightButton": return "右クリック";
                case "<Mouse>/middleButton": return "ホイールを押す";
                case "<Pointer>/delta":
                case "<Mouse>/delta": return "マウス";
                case "*/{Cancel}": return "Esc";
                case "<Keyboard>/leftShift": return "Shift";
                case "<Keyboard>/leftCtrl": return "Ctrl";
                case "<Keyboard>/space": return "Space";
            }
            if (IsWheel(path)) return WheelLabel;
            if (!path.StartsWith("<Keyboard>/", StringComparison.Ordinal)) return "";
            return InputControlPath.ToHumanReadableString(path, InputControlPath.HumanReadableStringOptions.OmitDevice);
        }
    }
}
