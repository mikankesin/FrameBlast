using FrameBlast.Combat;
using FrameBlast.Enemies;

namespace FrameBlast.Bosses
{
    /// <summary>【見つめる瞳】攻撃するために絞りを開いている間だけ、中の瞳に当たる。閉じている間は弾かれる</summary>
    public class EyeArmor : BossArmor
    {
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

        protected override bool IsWeakTo(in Hit hit) => IsOpen;

        /// <summary>見つかって、しばらく動けなくなる（EyeVeil から呼ぶ）</summary>
        public void Expose(float time) => Break(time);
    }
}
