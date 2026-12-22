using System.Collections.Generic;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>ロード画面に出すヒントの一覧</summary>
    [CreateAssetMenu(fileName = "LoadingTips", menuName = "FrameBlast/ロード画面のヒント")]
    public class LoadingTips : ScriptableObject
    {
        [SerializeField] List<LoadingTip> tips = new List<LoadingTip>();

        public int Count => tips.Count;
        public LoadingTip this[int index] => tips[index];
    }
}
