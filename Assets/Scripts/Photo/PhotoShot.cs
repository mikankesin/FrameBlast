using FrameBlast.Combat;

namespace FrameBlast.Photography
{
    /// <summary>撃った写真 1 枚の中身</summary>
    public class PhotoShot
    {
        public Photo Photo { get; }
        /// <summary>写真が姿を変えた弾</summary>
        public Projectile Projectile { get; }
        /// <summary>狙った相手。いなければ null</summary>
        public AimTarget Target { get; }
        public Hit Hit { get; }
        /// <summary>1 枚だけで撃ったか（まとめて撃ったのではないか）</summary>
        public bool IsSolo { get; }

        public PhotoShot(Photo photo, Projectile projectile, AimTarget target, Hit hit, bool isSolo)
        {
            Photo = photo;
            Projectile = projectile;
            Target = target;
            Hit = hit;
            IsSolo = isSolo;
        }
    }
}
