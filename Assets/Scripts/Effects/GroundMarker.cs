using FrameBlast.Combat;
using UnityEngine;

namespace FrameBlast.Effects
{
    /// <summary>
    /// 地面に出す目印。敵の攻撃が当たる場所の予告や、フラッシュの光、現像トラップの枠に使う。
    /// 形（扇・輪・四角）に合わせて、地面のでこぼこに沿うメッシュを作る。
    /// fillTime をかけて内側から塗られていき、塗り終わってから holdTime たつと消える。
    /// </summary>
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class GroundMarker : MonoBehaviour
    {
        static readonly int ColorId = Shader.PropertyToID("_Color");
        static readonly int ProgressId = Shader.PropertyToID("_Progress");
        static readonly int AlphaId = Shader.PropertyToID("_Alpha");
        static readonly int SizeId = Shader.PropertyToID("_Size");

        /// <summary>地面から浮かせる高さ（m）</summary>
        const float Lift = 0.06f;
        /// <summary>地面を探し始める高さと、探す深さ（m）</summary>
        const float ProbeUp = 1.6f;
        const float ProbeDepth = 4.5f;

        [Tooltip("出るときと消えるときの時間（秒）")]
        [SerializeField, Min(0.01f)] float fadeTime = 0.15f;
        [Tooltip("メッシュの細かさ（m）。小さいほど、でこぼこに沿う")]
        [SerializeField, Min(0.2f)] float cell = 0.9f;

        MeshRenderer view;
        Mesh mesh;
        MaterialPropertyBlock block;
        Color color;
        Vector4 size;
        float fillTime;
        float endTime;
        float age;

        /// <summary>center を中心にした扇（angle が 360 なら輪）。inner より内側は空ける。角度は rotation の前を中心にした、左右を合わせた広さ</summary>
        public void ShowSector(Vector3 center, Quaternion rotation, float inner, float outer, float angle, Color tint, float fill, float hold)
        {
            float arc = angle * Mathf.Deg2Rad;
            int rings = Mathf.Clamp(Mathf.CeilToInt((outer - inner) / cell), 1, 10);
            int steps = Mathf.Clamp(Mathf.CeilToInt(arc * outer / cell), Mathf.CeilToInt(angle / 15f), 48);
            bool isRing = angle >= 359.5f;
            // 輪には横の端がないので、端の線が出ないように、とても広いことにする
            Vector4 span = new Vector4(outer - inner, isRing ? 10000f : arc * inner, isRing ? 10000f : arc * outer, 0f);
            Build(center, rotation, rings, steps, span, tint, fill, hold, (u, v) =>
            {
                float radius = Mathf.Lerp(inner, outer, u);
                float turn = (v - 0.5f) * arc;
                return new Vector3(Mathf.Sin(turn) * radius, 0f, Mathf.Cos(turn) * radius);
            });
        }

        /// <summary>start から rotation の前へ伸びる四角。start は、手前の辺の真ん中</summary>
        public void ShowRect(Vector3 start, Quaternion rotation, float width, float length, Color tint, float fill, float hold)
        {
            int rings = Mathf.Clamp(Mathf.CeilToInt(length / cell), 1, 24);
            int steps = Mathf.Clamp(Mathf.CeilToInt(width / cell), 1, 16);
            Build(start, rotation, rings, steps, new Vector4(length, width, width, 0f), tint, fill, hold, (u, v) => new Vector3((v - 0.5f) * width, 0f, u * length));
        }

        /// <summary>消す（攻撃をやめたときなど）</summary>
        public void Stop() => endTime = Mathf.Min(endTime, age);

        void Build(Vector3 origin, Quaternion rotation, int rings, int steps, Vector4 span, Color tint, float fill, float hold, System.Func<float, float, Vector3> shape)
        {
            transform.SetPositionAndRotation(origin, Quaternion.Euler(0f, rotation.eulerAngles.y, 0f));
            transform.localScale = Vector3.one;

            Vector3[] vertices = new Vector3[(rings + 1) * (steps + 1)];
            Vector2[] uvs = new Vector2[vertices.Length];
            int[] triangles = new int[rings * steps * 6];
            for (int r = 0; r <= rings; r++)
            {
                for (int s = 0; s <= steps; s++)
                {
                    int i = r * (steps + 1) + s;
                    uvs[i] = new Vector2(r / (float)rings, s / (float)steps);
                    vertices[i] = DropToGround(shape(uvs[i].x, uvs[i].y));
                    if (r == rings || s == steps) continue;
                    int t = (r * steps + s) * 6;
                    triangles[t] = i;
                    triangles[t + 1] = i + steps + 1;
                    triangles[t + 2] = i + 1;
                    triangles[t + 3] = i + 1;
                    triangles[t + 4] = i + steps + 1;
                    triangles[t + 5] = i + steps + 2;
                }
            }

            mesh = new Mesh { name = "GroundMarker", vertices = vertices, uv = uvs, triangles = triangles };
            mesh.RecalculateBounds();
            GetComponent<MeshFilter>().sharedMesh = mesh;

            view = GetComponent<MeshRenderer>();
            block = new MaterialPropertyBlock();
            color = tint;
            size = span;
            fillTime = fill;
            endTime = fill + hold;
            age = 0f;
            Apply();
        }

        Vector3 DropToGround(Vector3 local)
        {
            Vector3 point = transform.TransformPoint(local);
            float height = GroundProbe.TryFind(point + Vector3.up * ProbeUp, ProbeDepth, out RaycastHit ground) ? ground.point.y : transform.position.y;
            local.y = height + Lift - transform.position.y;
            return local;
        }

        void Update()
        {
            if (mesh == null) return;
            age += Time.deltaTime;
            Apply();
            if (age >= endTime + fadeTime) Destroy(gameObject);
        }

        void Apply()
        {
            float alpha = Mathf.Clamp01(age / fadeTime) * Mathf.Clamp01(1f - (age - endTime) / fadeTime);
            block.SetColor(ColorId, color);
            block.SetVector(SizeId, size);
            block.SetFloat(ProgressId, fillTime > 0f ? Mathf.Clamp01(age / fillTime) : 1f);
            block.SetFloat(AlphaId, alpha);
            view.SetPropertyBlock(block);
        }

        void OnDestroy()
        {
            if (mesh != null) Destroy(mesh);
        }
    }
}
