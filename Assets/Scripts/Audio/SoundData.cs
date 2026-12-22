using UnityEngine;

namespace FrameBlast.Audio
{
    /// <summary>
    /// 音 1 つ分。鳴らす側はこれを指定するので、音を替えるときは、ここの clips を入れ替えるだけでよい。
    /// clips が空なら、何も鳴らない（音がまだ見つかっていないものは、空のままにしておける）。
    /// </summary>
    [CreateAssetMenu(fileName = "Sound", menuName = "FrameBlast/音/効果音")]
    public class SoundData : ScriptableObject
    {
        [Tooltip("鳴らす音。2 つ以上入れると、続けて同じ音にならないように選ぶ")]
        [SerializeField] AudioClip[] clips = new AudioClip[0];
        [SerializeField] SoundBus bus = SoundBus.Effects;
        [Tooltip("ほかの音とそろえるための大きさ")]
        [SerializeField, Range(0f, 1f)] float volume = 1f;
        [Tooltip("音の高さの範囲。鳴らすたびに少し変えると、くり返しに聞こえにくい")]
        [SerializeField] Vector2 pitch = Vector2.one;
        [Tooltip("前に鳴らしてから、この時間（秒）がたつまでは鳴らさない。同時にたくさん重なって、うるさくなるのを防ぐ")]
        [SerializeField, Min(0f)] float minInterval = 0.05f;

        [Header("場所のある音のとき")]
        [Tooltip("この距離までは、いちばん大きく聞こえる（m）")]
        [SerializeField, Min(0.1f)] float nearDistance = 4f;
        [Tooltip("この距離で聞こえなくなる（m）")]
        [SerializeField, Min(1f)] float farDistance = 35f;

        public int ClipCount => clips.Length;
        public SoundBus Bus => bus;
        public float Volume => volume;
        public float MinInterval => minInterval;
        public float NearDistance => nearDistance;
        public float FarDistance => farDistance;

        public AudioClip ClipAt(int index) => clips[index];
        public float RandomPitch() => Random.Range(pitch.x, pitch.y);
    }
}
