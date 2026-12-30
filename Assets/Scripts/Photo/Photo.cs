using FrameBlast.Abilities;
using FrameBlast.Combat;
using UnityEngine;

namespace FrameBlast.Photography
{
    /// <summary>
    /// 1 枚の写真。撮った瞬間に、何がどう写っていたかを記録する。
    /// ・共通：被写体・種類・属性・写りの良さ
    /// ・モンスターのときだけ：部位・撮った方向・撮った高さ
    /// ・撮ったときのモード（PhotoModes）。能力は、そのモードで撮った写真にだけ乗る
    /// </summary>
    public class Photo
    {
        /// <summary>主役として写った被写体</summary>
        public SubjectData Subject { get; }
        /// <summary>被写体の種類</summary>
        public SubjectKind Kind => Subject.Kind;
        /// <summary>この写真の属性。属性を使えるようになるまでは、どれも無属性（PlayerAbilities.AllowsElements）</summary>
        public Element Element => PlayerAbilities.AllowsElements ? Subject.Element : Element.None;
        /// <summary>写りの良さ（0〜1）。撃ったときの強さになる</summary>
        public float Quality { get; }
        /// <summary>写りの良さで決まる倍率。range は、いちばん悪いときと、いちばん良いときの倍率</summary>
        public float QualityScale(Vector2 range) => Mathf.Lerp(range.x, range.y, Quality);
        /// <summary>モードの能力が効く時間にかける倍率。撮ったときの装備で決まる</summary>
        public float AbilityTimeScale { get; set; } = 1f;
        /// <summary>モードの能力が効く時間（秒）。range は、写りがいちばん悪いときと、いちばん良いときの時間</summary>
        public float AbilityTime(Vector2 range) => QualityScale(range) * AbilityTimeScale;
        /// <summary>写っていた部位（モンスター以外は None）</summary>
        public BodyPart Part { get; }
        /// <summary>どちら側から撮ったか（モンスターのときに使う）</summary>
        public ShotDirection Direction { get; }
        /// <summary>どの高さから撮ったか（モンスターのときに使う）</summary>
        public ShotElevation Elevation { get; }
        /// <summary>写っていた動き（動いているものを撮ったとき。止まっていれば None）</summary>
        public PhotoMotion Motion { get; }
        /// <summary>撮ったときのモードの能力。「ふつう」なら null</summary>
        public CameraAbilityData Mode { get; }
        /// <summary>required の能力が乗っているか。required が null なら、いつでも true</summary>
        public bool Carries(CameraAbilityData required) => required == null || Mode == required;
        /// <summary>撮った時刻（ゲーム開始からの秒）</summary>
        public float TakenAt { get; }
        /// <summary>写っている絵。手札からなくなると消える。なければ null</summary>
        public RenderTexture Image => Picture?.Image;
        /// <summary>絵と、それを見分ける名前。なければ null</summary>
        public PhotoPicture Picture { get; private set; }

        public Photo(SubjectData subject, float quality, BodyPart part, ShotDirection direction, ShotElevation elevation, float takenAt, PhotoMotion motion = PhotoMotion.None, CameraAbilityData mode = null)
        {
            Subject = subject;
            Quality = quality;
            Part = part;
            Direction = direction;
            Elevation = elevation;
            TakenAt = takenAt;
            Motion = motion;
            Mode = mode;
        }

        /// <summary>絵を付ける。この写真が持ち主になる</summary>
        public void AttachPicture(PhotoPicture picture)
        {
            ReleaseImage();
            Picture = picture;
        }

        /// <summary>同じ内容で、別の絵を持つ写真（焼き増し）</summary>
        public Photo Reprint(PhotoPicture picture)
        {
            return new Photo(Subject, Quality, Part, Direction, Elevation, TakenAt, Motion, Mode) { AbilityTimeScale = AbilityTimeScale, Picture = picture };
        }

        /// <summary>絵を消して、メモリーを空ける</summary>
        public void ReleaseImage()
        {
            Picture?.Release();
            Picture = null;
        }
    }
}
