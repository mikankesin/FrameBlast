using System;
using FrameBlast.Combat;
using UnityEngine;

namespace FrameBlast.Photography
{
    /// <summary>
    /// 1 枚の写真。撮った瞬間に、何がどう写っていたかを記録する。
    /// ・共通：被写体・種類・属性・写りの良さ
    /// ・モンスターのときだけ：部位・撮った方向・撮った高さ
    /// </summary>
    public class Photo
    {
        /// <summary>主役として写った被写体</summary>
        public SubjectData Subject { get; }
        /// <summary>被写体の種類</summary>
        public SubjectKind Kind => Subject.Kind;
        /// <summary>被写体の属性</summary>
        public Element Element => Subject.Element;
        /// <summary>写りの良さ（0〜1）。撃ったときの強さになる</summary>
        public float Quality { get; }
        /// <summary>写りの良さで決まる倍率。range は、いちばん悪いときと、いちばん良いときの倍率</summary>
        public float QualityScale(Vector2 range) => Mathf.Lerp(range.x, range.y, Quality);
        /// <summary>写っていた部位（モンスター以外は None）</summary>
        public BodyPart Part { get; }
        /// <summary>どちら側から撮ったか（モンスターのときに使う）</summary>
        public ShotDirection Direction { get; }
        /// <summary>どの高さから撮ったか（モンスターのときに使う）</summary>
        public ShotElevation Elevation { get; }
        /// <summary>写っていた動き（動いているものを撮ったとき。止まっていれば None）</summary>
        public PhotoMotion Motion { get; }
        /// <summary>撮った時刻（ゲーム開始からの秒）</summary>
        public float TakenAt { get; }
        /// <summary>写っている絵。手札からなくなると消える。なければ null</summary>
        public RenderTexture Image { get; private set; }
        /// <summary>絵を見分ける名前。セーブのファイル名になる</summary>
        public string ImageId { get; private set; }

        public Photo(SubjectData subject, float quality, BodyPart part, ShotDirection direction, ShotElevation elevation, float takenAt, PhotoMotion motion = PhotoMotion.None)
        {
            Subject = subject;
            Quality = quality;
            Part = part;
            Direction = direction;
            Elevation = elevation;
            TakenAt = takenAt;
            Motion = motion;
        }

        /// <summary>撮った絵を付ける。この写真が持ち主になる</summary>
        public void AttachImage(RenderTexture image) => AttachImage(image, Guid.NewGuid().ToString("N"));

        /// <summary>セーブしてあった絵を付ける。この写真が持ち主になる</summary>
        public void AttachImage(RenderTexture image, string imageId)
        {
            ReleaseImage();
            Image = image;
            ImageId = imageId;
        }

        /// <summary>絵を消して、メモリーを空ける</summary>
        public void ReleaseImage()
        {
            if (Image == null) return;
            Image.Release();
            UnityEngine.Object.Destroy(Image);
            Image = null;
        }
    }
}
