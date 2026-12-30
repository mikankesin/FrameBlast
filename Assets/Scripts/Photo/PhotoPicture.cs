using System;
using FrameBlast.Decorations;
using UnityEngine;

namespace FrameBlast.Photography
{
    /// <summary>写真の絵 1 枚と、それを見分ける名前。作ったものが持ち主で、いらなくなったら Release する</summary>
    public class PhotoPicture
    {
        /// <summary>デコした絵の縦の大きさ（ピクセル）。スタンプがきれいに見えるように、撮った絵より細かくする</summary>
        const int DecoratedHeight = 720;

        RenderTexture decorated;
        DecoSet decoSet;

        /// <summary>見せる絵。デコしてあれば、デコした絵</summary>
        public RenderTexture Image => decorated != null ? decorated : Original;
        /// <summary>撮ったままの絵。ファイルに残すのはこちらで、デコはいつでもやり直せる</summary>
        public RenderTexture Original { get; private set; }
        /// <summary>この絵のデコ。していなければ null</summary>
        public PhotoDecoration Decoration { get; private set; }
        /// <summary>セーブのファイル名になる</summary>
        public string Id { get; }

        /// <summary>今撮った絵</summary>
        public PhotoPicture(RenderTexture image) : this(image, Guid.NewGuid().ToString("N")) { }

        /// <summary>セーブしてあった絵</summary>
        public PhotoPicture(RenderTexture image, string id)
        {
            Original = image;
            Id = id;
        }

        /// <summary>デコを描き直す。空のデコなら、撮ったままの絵に戻す</summary>
        public void Decorate(PhotoDecoration decoration, DecoSet set)
        {
            if (Original == null) return;
            if (decoration == null || decoration.IsEmpty)
            {
                Decoration = null;
                Destroy(ref decorated);
                return;
            }
            Decoration = decoration;
            decoSet = set;
            if (decorated == null) decorated = PhotoImageRecorder.CreateImage(Mathf.RoundToInt(DecoratedHeight * DecoPainter.Aspect), DecoratedHeight);
            set.Painter.Paint(Original, decoration, decorated);
        }

        /// <summary>デコも含めて同じ絵を、もう 1 枚作る</summary>
        public PhotoPicture Duplicate()
        {
            if (Original == null) return null;
            RenderTexture image = PhotoImageRecorder.CreateImage(Original.width, Original.height);
            Graphics.Blit(Original, image);
            // 小さいカードでは縮小した絵が使われるので、それも作り直す（作らないと真っ白になる）
            image.GenerateMips();
            PhotoPicture copy = new PhotoPicture(image);
            if (Decoration != null) copy.Decorate(Decoration.Clone(), decoSet);
            return copy;
        }

        /// <summary>絵を消して、メモリーを空ける</summary>
        public void Release()
        {
            Destroy(ref decorated);
            RenderTexture original = Original;
            Destroy(ref original);
            Original = null;
        }

        static void Destroy(ref RenderTexture image)
        {
            if (image == null) return;
            image.Release();
            UnityEngine.Object.Destroy(image);
            image = null;
        }
    }
}
