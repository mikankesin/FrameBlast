using System;
using UnityEngine;

namespace FrameBlast.Photography
{
    /// <summary>写真の絵 1 枚と、それを見分ける名前。作ったものが持ち主で、いらなくなったら Release する</summary>
    public class PhotoPicture
    {
        public RenderTexture Image { get; private set; }
        /// <summary>セーブのファイル名になる</summary>
        public string Id { get; }

        /// <summary>今撮った絵</summary>
        public PhotoPicture(RenderTexture image) : this(image, Guid.NewGuid().ToString("N")) { }

        /// <summary>セーブしてあった絵</summary>
        public PhotoPicture(RenderTexture image, string id)
        {
            Image = image;
            Id = id;
        }

        /// <summary>絵を消して、メモリーを空ける</summary>
        public void Release()
        {
            if (Image == null) return;
            Image.Release();
            UnityEngine.Object.Destroy(Image);
            Image = null;
        }
    }
}
