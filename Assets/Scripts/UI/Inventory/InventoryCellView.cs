using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>持ち物・お店・作業台の画面のマス 1 つ。押すと、右に説明を出す</summary>
    public class InventoryCellView : MonoBehaviour
    {
        [SerializeField] Button button;
        [SerializeField] ItemIconView icon;
        [SerializeField] TMP_Text caption;
        [Tooltip("選んでいるときだけ出す縁")]
        [SerializeField] GameObject selectedOutline;
        [Tooltip("付けているときだけ出す目印")]
        [SerializeField] GameObject equippedMark;

        public event Action<InventoryCellView> Clicked;

        public InventoryEntry Entry { get; private set; }
        public GameObject SelectObject => button.gameObject;

        void Awake()
        {
            button.onClick.AddListener(() => Clicked?.Invoke(this));
        }

        public void Bind(InventoryEntry entry, bool selected)
        {
            Entry = entry;
            if (entry.Photo != null) icon.Show(entry.Photo);
            else icon.Show(entry.Item);
            caption.text = entry.Caption;
            selectedOutline.SetActive(selected);
            equippedMark.SetActive(entry.Equipped);
        }
    }
}
