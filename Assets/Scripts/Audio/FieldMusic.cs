using FrameBlast.Enemies;
using UnityEngine;

namespace FrameBlast.Audio
{
    /// <summary>フィールドの BGM。敵と戦っている間は、戦闘の曲に替える。戦闘の曲が空なら、替えずに流し続ける</summary>
    public class FieldMusic : MonoBehaviour
    {
        [SerializeField] MusicData field;
        [SerializeField] MusicData battle;
        [Tooltip("戦闘の曲に替わるときの時間（秒）")]
        [SerializeField, Min(0f)] float battleFadeTime = 0.8f;
        [Tooltip("戦いが終わってから、フィールドの曲に戻り始めるまでの時間（秒）")]
        [SerializeField, Min(0f)] float calmTime = 4f;
        [Tooltip("フィールドの曲に戻るときの時間（秒）")]
        [SerializeField, Min(0f)] float fieldFadeTime = 3f;

        float lastFightTime = float.NegativeInfinity;

        void Start() => MusicPlayer.Play(field);

        void Update()
        {
            if (EnemyBrain.AnyFighting)
            {
                lastFightTime = Time.time;
                MusicPlayer.Play(battle, battleFadeTime);
            }
            else if (Time.time - lastFightTime > calmTime)
            {
                MusicPlayer.Play(field, fieldFadeTime);
            }
        }
    }
}
