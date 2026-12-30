using FrameBlast.Combat;
using FrameBlast.Enemies;

namespace FrameBlast.Bosses
{
    /// <summary>
    /// 【霧鏡のフクロウ】攻撃するために絞りを開いている間だけ、中の瞳に当たる。閉じている間は弾かれる。
    /// 姿を消している間（EyeVeil）は、開いていても当たらない。
    /// </summary>
    public class EyeArmor : BossArmor
    {
        EyeVeil veil;

        /// <summary>絞りが開いているか</summary>
        public bool IsOpen
        {
            get
            {
                switch (Brain.State)
                {
                    case EnemyState.Attack:
                    case EnemyState.Down:
                    case EnemyState.Immobilized:
                    case EnemyState.Dead:
                        return true;
                    default:
                        return false;
                }
            }
        }

        protected override void Awake()
        {
            base.Awake();
            veil = GetComponent<EyeVeil>();
        }

        protected override bool IsWeakTo(in Hit hit) => IsOpen && (veil == null || !veil.IsHidden);

        /// <summary>見つかって、しばらく動けなくなる（EyeVeil から呼ぶ）</summary>
        public void Expose(float time) => Break(time);
    }
}
