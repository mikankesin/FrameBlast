using UnityEngine;

namespace FrameBlast.Effects
{
    /// <summary>2 つの場所の間に走る稲妻。細かく形を変えながら、細くなって消える</summary>
    [RequireComponent(typeof(LineRenderer))]
    public class LightningArc : MonoBehaviour
    {
        [Tooltip("消えるまでの時間（秒）")]
        [SerializeField, Min(0.02f)] float lifetime = 0.28f;
        [Tooltip("形を変える間隔（秒）")]
        [SerializeField, Min(0.01f)] float jitterInterval = 0.04f;
        [Tooltip("折れる幅（長さにかける割合）")]
        [SerializeField, Range(0f, 0.5f)] float jitter = 0.09f;
        [Tooltip("折れる間隔（m）")]
        [SerializeField, Min(0.05f)] float segmentLength = 0.45f;

        LineRenderer line;
        Vector3 start;
        Vector3 end;
        float width;
        float age;
        float nextJitter;

        void Awake()
        {
            line = GetComponent<LineRenderer>();
            width = line.widthMultiplier;
        }

        /// <summary>from から to へ走らせる。終わると自分で消える</summary>
        public void Play(Vector3 from, Vector3 to, Color color)
        {
            start = from;
            end = to;
            line.startColor = line.endColor = color;
            Shape();
        }

        void Update()
        {
            age += Time.deltaTime;
            if (age >= lifetime)
            {
                Destroy(gameObject);
                return;
            }
            line.widthMultiplier = width * (1f - age / lifetime);
            if (age >= nextJitter) Shape();
        }

        void Shape()
        {
            nextJitter = age + jitterInterval;
            float length = Vector3.Distance(start, end);
            int count = Mathf.Max(3, Mathf.CeilToInt(length / segmentLength) + 1);
            line.positionCount = count;
            for (int i = 0; i < count; i++)
            {
                float t = i / (count - 1f);
                // 両端は動かさず、真ん中ほど大きく折る
                float bend = Mathf.Sin(t * Mathf.PI) * length * jitter;
                line.SetPosition(i, Vector3.Lerp(start, end, t) + Random.insideUnitSphere * bend);
            }
        }
    }
}
