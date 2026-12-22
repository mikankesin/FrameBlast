using UnityEngine;

namespace FrameBlast.Skills
{
    /// <summary>星の見た目のメッシュを作る。水平に寝かせた、真ん中がふくらんだ星（外側の半径 1 m）</summary>
    [RequireComponent(typeof(MeshFilter))]
    public class SkillStarMesh : MonoBehaviour
    {
        [SerializeField, Range(3, 12)] int points = 5;
        [Tooltip("へこんだところの半径（m）")]
        [SerializeField, Range(0.1f, 0.95f)] float innerRadius = 0.45f;
        [Tooltip("真ん中の厚みの半分（m）")]
        [SerializeField, Min(0f)] float thickness = 0.22f;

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
            int rim = points * 2;
            Vector3[] vertices = new Vector3[rim + 2];
            Vector2[] uv = new Vector2[vertices.Length];
            Color[] colors = new Color[vertices.Length];
            int[] triangles = new int[rim * 6];
            int top = rim;
            int bottom = rim + 1;

            for (int i = 0; i < rim; i++)
            {
                float angle = i * Mathf.PI / points;
                float radius = i % 2 == 0 ? 1f : innerRadius;
                vertices[i] = new Vector3(Mathf.Sin(angle) * radius, 0f, Mathf.Cos(angle) * radius);
                uv[i] = new Vector2(vertices[i].x, vertices[i].z) * 0.5f + Vector2.one * 0.5f;
                // とがった先ほど明るくして、回ったときに光の輪に見せる
                colors[i] = new Color(1f, 1f, 1f, i % 2 == 0 ? 1f : 0.6f);

                int next = (i + 1) % rim;
                triangles[i * 6] = top; triangles[i * 6 + 1] = i; triangles[i * 6 + 2] = next;
                triangles[i * 6 + 3] = bottom; triangles[i * 6 + 4] = next; triangles[i * 6 + 5] = i;
            }
            vertices[top] = Vector3.up * thickness;
            vertices[bottom] = Vector3.down * thickness;
            uv[top] = uv[bottom] = Vector2.one * 0.5f;
            colors[top] = colors[bottom] = new Color(1f, 1f, 1f, 0.5f);

            Mesh result = new Mesh { name = "SkillStar", vertices = vertices, uv = uv, colors = colors, triangles = triangles };
            result.RecalculateNormals();
            result.RecalculateBounds();
            return result;
        }
    }
}
