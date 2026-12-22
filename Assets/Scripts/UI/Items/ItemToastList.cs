using System.Collections.Generic;
using FrameBlast.Items;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>手に入れたアイテムを、画面の左に並べて知らせる。同じものは 1 行にまとめる</summary>
    public class ItemToastList : MonoBehaviour
    {
        [SerializeField] ItemCollector collector;
        [SerializeField] ItemToastView toastPrefab;
        [Tooltip("一度に出す行の数。超えたら、古いものから消す")]
        [SerializeField, Min(1)] int maxRows = 6;

        readonly List<ItemToastView> showing = new List<ItemToastView>();
        readonly Stack<ItemToastView> unused = new Stack<ItemToastView>();

        void OnEnable()
        {
            collector.Collected += OnCollected;
        }

        void OnDisable()
        {
            collector.Collected -= OnCollected;
        }

        void OnCollected(ItemData item, int count)
        {
            ItemToastView same = showing.Find(t => t.Item == item);
            if (same != null)
            {
                same.Add(count);
                return;
            }

            if (showing.Count == maxRows) Hide(0);
            ItemToastView toast = unused.Count > 0 ? unused.Pop() : Instantiate(toastPrefab, transform);
            toast.gameObject.SetActive(true);
            toast.transform.SetAsLastSibling();
            toast.Show(item, count);
            showing.Add(toast);
        }

        void Update()
        {
            for (int i = showing.Count - 1; i >= 0; i--) if (showing[i].IsFinished) Hide(i);
        }

        void Hide(int index)
        {
            ItemToastView toast = showing[index];
            showing.RemoveAt(index);
            toast.gameObject.SetActive(false);
            unused.Push(toast);
        }
    }
}
