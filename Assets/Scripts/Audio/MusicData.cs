using UnityEngine;

namespace FrameBlast.Audio
{
    /// <summary>BGM 1 曲分。曲を替えるときは、ここの clip を入れ替える。空なら、その場面では曲が替わらない</summary>
    [CreateAssetMenu(fileName = "Music", menuName = "FrameBlast/音/BGM")]
    public class MusicData : ScriptableObject
    {
        [SerializeField] AudioClip clip;
        [SerializeField, Range(0f, 1f)] float volume = 0.6f;
        [Tooltip("曲の終わりのこの時間（秒）に、次のくり返しを重ねて始める。\n最後がだんだん消える曲に使う。つなぎ目なくくり返せる曲なら 0")]
        [SerializeField, Min(0f)] float loopOverlap;
        [Tooltip("途中でほかの曲に替わったあと、戻ってきたら続きから流すか")]
        [SerializeField] bool resumes;

        public AudioClip Clip => clip;
        public float Volume => volume;
        public float LoopOverlap => loopOverlap;
        public bool Resumes => resumes;
    }
}
