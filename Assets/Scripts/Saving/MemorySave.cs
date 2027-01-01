using System;
using FrameBlast.Decorations;
using FrameBlast.Photography;

namespace FrameBlast.Saving
{
    /// <summary>セーブに残す、思い出の写真 1 枚。絵は別のファイルにある（PhotoImageStore）</summary>
    [Serializable]
    public class MemorySave
    {
        public string image;
        public PhotoDecoration decoration = new PhotoDecoration();

        public MemorySave() { }

        public MemorySave(PhotoPicture picture)
        {
            image = picture.Id;
            // 裏で書いている間にデコが変わってもよいように、写し取る
            if (picture.Decoration != null) decoration = picture.Decoration.Clone();
        }

        /// <summary>写真に戻す。絵のファイルがなければ null</summary>
        public PhotoPicture ToPicture(GameDataCatalog catalog, PhotoImageStore images)
        {
            PhotoPicture picture = images.Load(image);
            picture?.Decorate(decoration, catalog.Decorations);
            return picture;
        }
    }
}
