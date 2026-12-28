using System;
using FrameBlast.Photography;
using FrameBlast.Skills;

namespace FrameBlast.Bestiary
{
    /// <summary>
    /// 図鑑の 1 ページの、今の記録。条件ごとに、合った写真を 1 枚ずつ持つ。
    /// 写真の持ち主はここなので、スキルや画面は借りて使う。1 枚で 2 つの条件に合うこともある。
    /// </summary>
    public class MonsterRecord
    {
        readonly Photo[] photos;

        public MonsterBookPage Page { get; }
        /// <summary>一度でも撮ったか。撮るまでは、名前も条件も分からない</summary>
        public bool IsKnown { get; set; }
        /// <summary>スキルの属性を変えるのに使った写真。変えていなければ null</summary>
        public Photo ElementPhoto { get; private set; }
        /// <summary>覚えたスキル。条件がそろうまでは null</summary>
        public PhotoSkill Skill { get; set; }

        public int DoneCount => Array.FindAll(photos, photo => photo != null).Length;
        public bool IsComplete => DoneCount == photos.Length;

        public MonsterRecord(MonsterBookPage page)
        {
            Page = page;
            photos = new Photo[page.Goals.Count];
        }

        /// <summary>goal 番目の条件に合った写真。まだなら null</summary>
        public Photo PhotoAt(int goal) => photos[goal];

        /// <summary>モンスターが写っている写真のうち、いちばん写りの良いもの。スキルの強さになる</summary>
        public Photo BestPhoto
        {
            get
            {
                Photo best = null;
                foreach (Photo photo in photos)
                {
                    if (photo == null || photo.Subject != Page.Monster) continue;
                    if (best == null || photo.Quality > best.Quality) best = photo;
                }
                return best;
            }
        }

        /// <summary>goal 番目の写真を替える。どこにも使わなくなった前の写真は、絵を消す</summary>
        public void SetPhoto(int goal, Photo photo)
        {
            Photo previous = photos[goal];
            photos[goal] = photo;
            if (previous != null && Array.IndexOf(photos, previous) < 0) previous.ReleaseImage();
        }

        /// <summary>属性の写真を替える。前の写真の絵は消す</summary>
        public void SetElementPhoto(Photo photo)
        {
            if (ElementPhoto != photo) ElementPhoto?.ReleaseImage();
            ElementPhoto = photo;
        }

        public void ReleaseImages()
        {
            foreach (Photo photo in photos) photo?.ReleaseImage();
            ElementPhoto?.ReleaseImage();
        }
    }
}
