using System;
using UnityEngine.InputSystem;

namespace FrameBlast.UI
{
    /// <summary>画面に出す、ボタンの名前。キーボードとマウスの割り当てから作る</summary>
    public static class InputLabels
    {
        public static string Of(InputAction action)
        {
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

        /// <summary>上下左右のように、いくつかのキーで 1 つの操作になっているもの。例：WASD</summary>
        static string Composite(InputAction action, int index)
        {
            string up = "", left = "", down = "", right = "";
            for (int i = index + 1; i < action.bindings.Count && action.bindings[i].isPartOfComposite; i++)
            {
                InputBinding part = action.bindings[i];
                string key = Of(part.effectivePath);
                if (part.name == "up" && up == "") up = key;
                else if (part.name == "left" && left == "") left = key;
                else if (part.name == "down" && down == "") down = key;
                else if (part.name == "right" && right == "") right = key;
            }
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
                case "<Pointer>/delta": return "マウス";
                case "<Keyboard>/leftShift": return "Shift";
                case "<Keyboard>/leftCtrl": return "Ctrl";
                case "<Keyboard>/space": return "Space";
            }
            if (path.StartsWith("<Mouse>/scroll", StringComparison.Ordinal)) return "ホイール";
            if (!path.StartsWith("<Keyboard>/", StringComparison.Ordinal)) return "";
            return InputControlPath.ToHumanReadableString(path, InputControlPath.HumanReadableStringOptions.OmitDevice);
        }
    }
}
