using System;

namespace FrameBlast.Saving
{
    /// <summary>セーブに残す、拾ったあとのアイテムの場所 1 つ</summary>
    [Serializable]
    public class PickupSave
    {
        /// <summary>どこのアイテムか（PickupSaver.KeyOf）</summary>
        public string key;
        /// <summary>また落ちるまでの残り時間（秒）。マイナスなら、もう落ちない</summary>
        public float waitLeft;
    }
}
