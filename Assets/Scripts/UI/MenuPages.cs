using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>メニューのページ（装備・合成・持ち物）を切り替える。前に開いていたページを覚えておく</summary>
    public class MenuPages : MonoBehaviour
    {
        [Serializable]
        class Page
        {
            [Tooltip("ページの中身")]
            public GameObject root;
            [Tooltip("押すとこのページを開くボタン")]
            public Button tab;
            [Tooltip("開いているときだけ出す目印")]
            public GameObject selectedMark;
        }

        [Header("入力")]
        [Tooltip("InputSystem_Actions の UI/PreviousPage")]
        [SerializeField] InputActionReference previousAction;
        [Tooltip("InputSystem_Actions の UI/NextPage")]
        [SerializeField] InputActionReference nextAction;

        [SerializeField] Page[] pages;

        int current;

        void Awake()
        {
            for (int i = 0; i < pages.Length; i++)
            {
                int index = i;
                pages[i].tab.onClick.AddListener(() => Show(index));
            }
        }

        void OnEnable()
        {
            previousAction.action.Enable();
            nextAction.action.Enable();
            Show(current);
        }

        void Update()
        {
            if (previousAction.action.WasPressedThisFrame()) Show((current + pages.Length - 1) % pages.Length);
            else if (nextAction.action.WasPressedThisFrame()) Show((current + 1) % pages.Length);
        }

        /// <summary>root のページを開く。メニューが閉じていれば、次に開いたときに出す</summary>
        public void Open(GameObject root)
        {
            int index = Array.FindIndex(pages, p => p.root == root);
            if (index < 0) return;
            if (isActiveAndEnabled) Show(index);
            else current = index;
        }

        /// <summary>root のページを出しているか</summary>
        public bool IsShowing(GameObject root) => isActiveAndEnabled && pages[current].root == root;

        void Show(int index)
        {
            current = index;
            // 閉じるページを先に消す（選んでいるボタンが、開くページのものになるように）
            for (int i = 0; i < pages.Length; i++) if (i != index) pages[i].root.SetActive(false);
            pages[index].root.SetActive(true);
            for (int i = 0; i < pages.Length; i++) pages[i].selectedMark.SetActive(i == index);
        }
    }
}
