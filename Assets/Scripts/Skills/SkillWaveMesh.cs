using UnityEngine;

namespace FrameBlast.Skills
{
    /// <summary>波の見た目のメッシュを作る。真ん中が前に出た弧で、上の方が前に丸まる（横幅の半分 1 m・高さ 1 m）</summary>
    [RequireComponent(typeof(MeshFilter))]
    public class SkillWaveMesh : MonoBehaviour
    {
        [SerializeField, Range(4, 64)] int columns = 28;
        [SerializeField, Range(2, 16)] int rows = 7;
        [Tooltip("弧の端が、真ん中よりどれだけ後ろに下がるか")]
        [SerializeField] float bow = 0.55f;
        [Tooltip("上の端が、どれだけ前に丸まるか")]
        [SerializeField] float curl = 0.35f;

        Mesh mesh;

        void Awake()
        {
            mesh = Build();
            GetComponent<MeshFilter>().sharedMesh = mesh;
        }

        void OnDestroy()
        {
            if (mesh != null) Destroy(mesh);
        }

        Mesh Build()
        {
            int width = columns + 1;
            Vector3[] vertices = new Vector3[width * (rows + 1)];
            Vector2[] uv = new Vector2[vertices.Length];
            Color[] colors = new Color[vertices.Length];
            int[] triangles = new int[columns * rows * 6];

            for (int y = 0; y <= rows; y++)
            {
                float v = (float)y / rows;
                for (int x = 0; x < width; x++)
                {
                    float u = (float)x / columns;
                    float side = u * 2f - 1f;
                    // 端に行くほど低くして、弧の先をとがらせる
                    float tall = Mathf.Sqrt(Mathf.Clamp01(1f - side * side));
                    int i = y * width + x;
                    vertices[i] = new Vector3(side, v * tall, -bow * side * side + curl * v * v * tall);
                    uv[i] = new Vector2(u, v);
                    colors[i] = new Color(1f, 1f, 1f, tall * (1f - 0.55f * v));
                }
            }

            int t = 0;
            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < columns; x++)
                {
                    int i = y * width + x;
                    triangles[t++] = i; triangles[t++] = i + width; triangles[t++] = i + 1;
                    triangles[t++] = i + 1; triangles[t++] = i + width; triangles[t++] = i + width + 1;
                }
            }

            Mesh result = new Mesh { name = "SkillWave", vertices = vertices, uv = uv, colors = colors, triangles = triangles };
            result.RecalculateNormals();
            result.RecalculateBounds();
            return result;
        }
    }
}
