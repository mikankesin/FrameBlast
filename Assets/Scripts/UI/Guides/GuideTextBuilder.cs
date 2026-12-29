using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FrameBlast.UI
{
    /// <summary>案内の文を、文字とボタンの絵に分けて横に並べる。文の中の {Aim} などが、ボタンの絵になる</summary>
    public class GuideTextBuilder
    {
        const string PlayerMap = "Player";
        const string MenuMap = "UI";

        readonly InputActionAsset actions;
        readonly RectTransform content;
        readonly TMP_Text textPrefab;
        readonly GuideKeyView keyPrefab;
        readonly List<GameObject> pieces = new List<GameObject>();

        /// <param name="actions">ボタンの名前を調べる操作の一覧（InputSystem_Actions）</param>
        /// <param name="content">並べる場所</param>
        public GuideTextBuilder(InputActionAsset actions, RectTransform content, TMP_Text textPrefab, GuideKeyView keyPrefab)
        {
            this.actions = actions;
            this.content = content;
            this.textPrefab = textPrefab;
            this.keyPrefab = keyPrefab;
        }

        public void Clear()
        {
            foreach (GameObject piece in pieces) Object.Destroy(piece);
            pieces.Clear();
        }

        /// <summary>前の文を片付けて、text を並べる</summary>
        public void Build(string text)
        {
            Clear();
            int at = 0;
            while (at < text.Length)
            {
                int open = text.IndexOf('{', at);
                int close = open >= 0 ? text.IndexOf('}', open) : -1;
                if (close < 0)
                {
                    AddText(text.Substring(at));
                    return;
                }
                if (open > at) AddText(text.Substring(at, open - at));
                AddKey(text.Substring(open + 1, close - open - 1));
                at = close + 1;
            }
        }

        void AddText(string text)
        {
            TMP_Text piece = Object.Instantiate(textPrefab, content);
            piece.text = text.Trim();
            pieces.Add(piece.gameObject);
        }

        void AddKey(string actionName)
        {
            InputAction action = actions.FindActionMap(PlayerMap, true).FindAction(actionName) ?? actions.FindActionMap(MenuMap, true).FindAction(actionName);
            if (action == null)
            {
                Debug.LogWarning($"[Guide] 操作「{actionName}」がありません", content);
                AddText(actionName);
                return;
            }
            GuideKeyView piece = Object.Instantiate(keyPrefab, content);
            piece.Show(InputLabels.Of(action));
            pieces.Add(piece.gameObject);
        }
    }
}
