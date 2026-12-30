using System;
using FrameBlast.Decorations;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>デコの画面の、スタンプを選ぶページ</summary>
    public class DecoStampPage : MonoBehaviour
    {
        [SerializeField] DecoSet set;
        [SerializeField] DecoCellView cellPrefab;
        [SerializeField] RectTransform container;

        /// <summary>スタンプを選んだとき。id と、キーかゲームパッドで選んだかを渡す</summary>
        public event Action<string, bool> Chosen;

        void Awake()
        {
            foreach (DecoPicture stamp in set.Stamps)
            {
                DecoCellView cell = Instantiate(cellPrefab, container);
                cell.Show(stamp.Texture);
                cell.SetSelected(false);
                cell.SetBadge(false);
                cell.Chosen += bySubmit => Chosen?.Invoke(stamp.Id, bySubmit);
            }
        }
    }
}
