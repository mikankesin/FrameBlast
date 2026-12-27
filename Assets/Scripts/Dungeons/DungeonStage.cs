using System;
using UnityEngine;

namespace FrameBlast.Dungeons
{
    /// <summary>ダンジョン 1 つ分の名前と説明</summary>
    [Serializable]
    public class DungeonStage
    {
        [Tooltip("シーンの名前。Build Profiles の Scene List にも入れる")]
        [SerializeField] string scene;
        [Tooltip("名前の前に出す、小さい見出し。例：手ほどき 一")]
        [SerializeField] string heading;
        [Tooltip("名前。例：撮る")]
        [SerializeField] string title;
        [Tooltip("選ぶ画面に出す説明")]
        [SerializeField, TextArea] string summary;
        [Tooltip("選ぶ画面に出す写真（16:9）")]
        [SerializeField] Sprite picture;
        [Tooltip("選ぶ画面で、前のダンジョンとの間をあける（種類の変わり目）")]
        [SerializeField] bool startsGroup;

        public string Scene => scene;
        public string Heading => heading;
        public string Title => title;
        public string Summary => summary;
        public Sprite Picture => picture;
        public bool StartsGroup => startsGroup;
    }
}
