using UnityEngine;

namespace FrameBlast.Effects
{
    /// <summary>一瞬だけ出て、細くなって消える、まっすぐな光の筋</summary>
    [RequireComponent(typeof(LineRenderer))]
    public class LightStreak : MonoBehaviour
    {
        static readonly int ColorId = Shader.PropertyToID("_Color");

        [SerializeField, Min(0.05f)] float duration = 0.3f;
        [SerializeField, Min(0f)] float width = 0.35f;
        [SerializeField, Min(0f)] float brightness = 3f;

        LineRenderer line;
        float age;

        void Awake() => line = GetComponent<LineRenderer>();

        public void Show(Vector3 from, Vector3 to, Color color)
        {
            line.positionCount = 2;
            line.SetPosition(0, from);
            line.SetPosition(1, to);
            line.widthMultiplier = width;
            MaterialPropertyBlock block = new MaterialPropertyBlock();
            block.SetColor(ColorId, color * brightness);
            line.SetPropertyBlock(block);
        }

        void Update()
        {
            age += Time.deltaTime;
            line.widthMultiplier = width * Mathf.Clamp01(1f - age / duration);
            if (age >= duration) Destroy(gameObject);
        }
    }
}
