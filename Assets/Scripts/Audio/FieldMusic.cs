using FrameBlast.Enemies;
using UnityEngine;

namespace FrameBlast.Audio
{
    /// <summary>
    /// フィールドやダンジョンの BGM。敵と戦っている間は、戦闘の曲に替える。戦闘の曲が空なら、替えずに流し続ける。
    /// MusicArea（村など）の中にいる間は、その場所の曲を流す。
    /// </summary>
    public class FieldMusic : MonoBehaviour
    {
        [Tooltip("ふだん流す曲")]
        [SerializeField] MusicData field;
        [SerializeField] MusicData battle;
        [Tooltip("戦闘の曲に替わるときの時間（秒）")]
        [SerializeField, Min(0f)] float battleFadeTime = 0.8f;
        [Tooltip("戦いが終わってから、ふだんの曲に戻り始めるまでの時間（秒）")]
        [SerializeField, Min(0f)] float calmTime = 4f;
        [Tooltip("ふだんの曲に戻るときと、場所の曲に替わるときの時間（秒）")]
        [SerializeField, Min(0f)] float fieldFadeTime = 3f;

        [Tooltip("お店や作業台を開いたときに、その曲に替わる時間（秒）")]
        [SerializeField, Min(0f)] float facilityFadeTime = 1.2f;

        float lastFightTime = float.NegativeInfinity;

        void Start() => MusicPlayer.Play(field);

        void Update()
        {
            if (MusicArea.FacilityMusic != null)
            {
                MusicPlayer.Play(MusicArea.FacilityMusic, facilityFadeTime);
            }
            else if (EnemyBrain.AnyFighting)
            {
                lastFightTime = Time.time;
                MusicPlayer.Play(battle, battleFadeTime);
            }
            else if (Time.time - lastFightTime > calmTime)
            {
                MusicPlayer.Play(CalmMusic(), fieldFadeTime);
            }
        }

        /// <summary>戦っていないときの曲。曲が決まっている場所にいれば、その曲</summary>
        MusicData CalmMusic()
        {
            MusicData local = MusicArea.CurrentMusic;
            return local != null ? local : field;
        }
    }
}
