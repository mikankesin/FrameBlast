using FrameBlast.Audio;
using UnityEngine;

namespace FrameBlast.Enemies
{
    /// <summary>敵の種類ごとの音。攻撃の音は EnemyAttack、弾の音は Projectile の方で決める</summary>
    [CreateAssetMenu(fileName = "EnemySounds", menuName = "FrameBlast/音/敵の音")]
    public class EnemySoundData : ScriptableObject
    {
        [Tooltip("プレイヤーに気づいた。待ちぶせする敵は、正体を現した")]
        [SerializeField] SoundData notice;
        [Tooltip("ひるんだときの鳴き声")]
        [SerializeField] SoundData flinch;
        [SerializeField] SoundData death;

        [Header("進む音（はねる・歩く）")]
        [SerializeField] SoundData move;
        [Tooltip("この距離を進むごとに鳴らす（m）")]
        [SerializeField, Min(0.1f)] float moveInterval = 1.2f;

        [Header("守る敵だけ")]
        [SerializeField] SoundData guard;
        [Tooltip("守っている間に攻撃を受けた")]
        [SerializeField] SoundData guardHit;

        public SoundData Notice => notice;
        public SoundData Flinch => flinch;
        public SoundData Death => death;
        public SoundData Move => move;
        public float MoveInterval => moveInterval;
        public SoundData Guard => guard;
        public SoundData GuardHit => guardHit;
    }
}
