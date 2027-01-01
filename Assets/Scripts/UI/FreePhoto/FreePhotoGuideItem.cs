using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FrameBlast.UI
{
    /// <summary>フォトモードの操作の案内 1 つ分（ボタンの名前と、できること）</summary>
    [Serializable]
    public class FreePhotoGuideItem
    {
        [SerializeField] GuideKeyView key;
        [Tooltip("ボタンの名前を出す操作")]
        [SerializeField] InputActionReference[] actions = Array.Empty<InputActionReference>();

        public void Refresh() => key.Show(string.Join("・", actions.Select(action => InputLabels.Of(action.action))));
    }
}
