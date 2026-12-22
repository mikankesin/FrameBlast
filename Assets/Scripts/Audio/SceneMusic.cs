using UnityEngine;

namespace FrameBlast.Audio
{
    /// <summary>シーンが始まったら、決まった BGM を流す（タイトルなど）</summary>
    public class SceneMusic : MonoBehaviour
    {
        [SerializeField] MusicData music;

        void Start() => MusicPlayer.Play(music);
    }
}
