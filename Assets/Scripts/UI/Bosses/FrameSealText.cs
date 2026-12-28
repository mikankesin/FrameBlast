using System;
using FrameBlast.Bosses;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>思い出 1 つ分の、画面に出す言葉</summary>
    [Serializable]
    public class FrameSealText
    {
        [SerializeField] FrameSeal seal;
        [SerializeField] string title;
        [SerializeField] string hint;

        public FrameSeal Seal => seal;
        public string Title => title;
        public string Hint => hint;
    }
}
