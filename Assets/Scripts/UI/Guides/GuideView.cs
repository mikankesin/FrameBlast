using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using FrameBlast.Guides;

namespace FrameBlast.UI
{
    /// <summary>
    /// 操作の案内を、画面の上に出す。文の中の {Aim} などは、ボタンの絵に置き換える。
    /// やり終えると印が付き、次の行に変わる。メニューを開いている間は隠す。
    /// </summary>
    public class GuideView : MonoBehaviour
    {
        const string PlayerMap = "Player";
        const string MenuMap = "UI";

        [SerializeField] GuideRunner runner;
        [Tooltip("ボタンの名前を調べる操作の一覧（InputSystem_Actions）")]
        [SerializeField] InputActionAsset actions;
        [Header("表示")]
        [SerializeField] CanvasGroup group;
        [Tooltip("文とボタンを横に並べる場所")]
        [SerializeField] RectTransform content;
        [Tooltip("文の 1 切れ")]
        [SerializeField] TMP_Text textPrefab;
        [Tooltip("ボタンの絵")]
        [SerializeField] GuideKeyView keyPrefab;
        [Tooltip("やり終えたら出す印")]
        [SerializeField] Image doneMark;
        [Tooltip("左の縦線。やり終えたら色を変える")]
        [SerializeField] Image accent;
        [SerializeField] Color waitingColor = new Color(0.91f, 0.77f, 0.43f);
        [SerializeField] Color doneColor = new Color(0.62f, 0.9f, 0.6f);
        [SerializeField, Min(0.01f)] float fadeTime = 0.2f;
        [SerializeField] UiSoundSet sounds;

        readonly List<GameObject> pieces = new List<GameObject>();
        GuideLine shown;
        GuideLine wanted;

        void Awake()
        {
            group.alpha = 0f;
        }

        void OnEnable()
        {
            runner.LineChanged += OnLineChanged;
            runner.LineDone += OnLineDone;
        }

        void OnDisable()
        {
            runner.LineChanged -= OnLineChanged;
            runner.LineDone -= OnLineDone;
        }

        void OnLineChanged(GuideLine line) => wanted = line;

        void OnLineDone()
        {
            doneMark.enabled = true;
            accent.color = doneColor;
            sounds.Play(UiSound.Confirm);
        }

        void Update()
        {
            // 前の行が消えてから、次の行を出す
            bool changing = shown != wanted;
            float target = changing || shown == null ? 0f : 1f;
            group.alpha = Mathf.MoveTowards(group.alpha, target, Time.unscaledDeltaTime / fadeTime);
            if (changing && group.alpha <= 0f) Show(wanted);
            // メニューを開いている間は、時間が止まっている
            content.gameObject.SetActive(Time.timeScale > 0f && shown != null);
        }

        void Show(GuideLine line)
        {
            shown = line;
            foreach (GameObject piece in pieces) Destroy(piece);
            pieces.Clear();
            doneMark.enabled = false;
            accent.color = waitingColor;
            if (line != null) Build(line.Text);
        }

        /// <summary>text を、文とボタンに分けて並べる</summary>
        void Build(string text)
        {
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
            TMP_Text piece = Instantiate(textPrefab, content);
            piece.text = text;
            Place(piece.gameObject);
        }

        void AddKey(string actionName)
        {
            InputAction action = actions.FindActionMap(PlayerMap, true).FindAction(actionName) ?? actions.FindActionMap(MenuMap, true).FindAction(actionName);
            if (action == null)
            {
                Debug.LogWarning($"[Guide] 操作「{actionName}」がありません", this);
                AddText(actionName);
                return;
            }
            GuideKeyView piece = Instantiate(keyPrefab, content);
            piece.Show(InputLabels.Of(action));
            Place(piece.gameObject);
        }

        void Place(GameObject piece)
        {
            pieces.Add(piece);
            // やり終えた印は、いつも右の端に置く
            doneMark.transform.SetAsLastSibling();
        }
    }
}
