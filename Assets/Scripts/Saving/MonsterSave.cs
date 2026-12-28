using System;
using System.Collections.Generic;
using FrameBlast.Bestiary;
using FrameBlast.Photography;

namespace FrameBlast.Saving
{
    /// <summary>セーブに残す、モンスター図鑑の 1 ページ。撮ったことのあるモンスターだけ残す</summary>
    [Serializable]
    public class MonsterSave
    {
        public string monster;
        /// <summary>条件ごとの写真。まだのところは空</summary>
        public List<PhotoSave> photos = new List<PhotoSave>();
        /// <summary>スキルの属性を変えるのに使った写真。なければ空</summary>
        public PhotoSave element;

        public MonsterSave() { }

        public MonsterSave(MonsterRecord record)
        {
            monster = record.Page.Monster.Id;
            for (int i = 0; i < record.Page.Goals.Count; i++) photos.Add(new PhotoSave(record.PhotoAt(i)));
            element = new PhotoSave(record.ElementPhoto);
        }

        public void RestoreTo(MonsterLog log, GameDataCatalog catalog, PhotoImageStore images)
        {
            MonsterRecord record = log.Find(monster);
            if (record == null) return;

            // 1 枚で 2 つの条件に合った写真は、絵も 1 枚にまとめたまま戻す
            Dictionary<string, Photo> loaded = new Dictionary<string, Photo>();
            List<Photo> restored = new List<Photo>();
            foreach (PhotoSave save in photos)
            {
                bool hasImage = !string.IsNullOrEmpty(save.image);
                if (!hasImage || !loaded.TryGetValue(save.image, out Photo photo))
                {
                    photo = save.ToPhoto(catalog, images);
                    if (hasImage) loaded.Add(save.image, photo);
                }
                restored.Add(photo);
            }
            log.Restore(record, restored, element.ToPhoto(catalog, images));
        }
    }
}
