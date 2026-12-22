using System;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>持ち物画面の、種類を選ぶボタン</summary>
    public class CategoryTabView : MonoBehaviour
    {
        [SerializeField] InventoryCategory category;
        [SerializeField] Button button;
        [Tooltip("選んでいるときだけ出すもの")]
        [SerializeField] GameObject selectedMark;

        public event Action<InventoryCategory> Clicked;

        void Awake()
        {
            button.onClick.AddListener(() => Clicked?.Invoke(category));
        }

        public void SetSelected(InventoryCategory selected)
        {
            selectedMark.SetActive(selected == category);
        }
    }
}
