using UnityEngine;

namespace FrameBlast.Audio
{
    /// <summary>まわりのどこかから、ときどき鳴る音（洞窟の水のしずく・風など）。聞いている所のまわりで、毎回ちがう場所から鳴らす</summary>
    public class ScatteredSound : MonoBehaviour
    {
        [SerializeField] SoundData sound;
        [Tooltip("次に鳴るまでの時間（秒）。この間で、毎回変わる")]
        [SerializeField] Vector2 interval = new Vector2(4f, 11f);
        [Tooltip("聞いている所から、どれだけ離れた所で鳴らすか（m）")]
        [SerializeField] Vector2 distance = new Vector2(6f, 14f);
        [Tooltip("聞いている所から見た、鳴る高さ（m）")]
        [SerializeField] Vector2 height = new Vector2(0f, 4f);

        float nextTime;

        void OnEnable() => nextTime = Time.time + Random.Range(interval.x, interval.y);

        void Update()
        {
            if (Time.time < nextTime) return;
            nextTime = Time.time + Random.Range(interval.x, interval.y);
            Camera listener = Camera.main;
            if (listener == null) return;
            Vector3 offset = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward * Random.Range(distance.x, distance.y);
            offset.y = Random.Range(height.x, height.y);
            SoundPlayer.PlayAt(sound, listener.transform.position + offset);
        }
    }
}
