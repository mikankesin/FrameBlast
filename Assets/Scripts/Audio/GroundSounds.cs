using System;
using UnityEngine;

namespace FrameBlast.Audio
{
    /// <summary>
    /// 立っている場所に合った足音を選ぶ。
    /// 地形は塗ってあるもの（Terrain Layer）で、床や岩は名前で決める。水の中なら、いつも水の音にする。
    /// </summary>
    [CreateAssetMenu(fileName = "GroundSounds", menuName = "FrameBlast/音/足音")]
    public class GroundSounds : ScriptableObject
    {
        [Serializable]
        class TerrainSound
        {
            public TerrainLayer layer;
            public SoundData sound;
        }

        [Serializable]
        class ObjectSound
        {
            [Tooltip("物かマテリアルの名前に、この文字が入っていれば使う（上から順に調べる）")]
            public string nameContains;
            public SoundData sound;
        }

        [SerializeField] TerrainSound[] terrainSounds = new TerrainSound[0];
        [Tooltip("上のどれでもない地形")]
        [SerializeField] SoundData otherTerrain;
        [SerializeField] ObjectSound[] objectSounds = new ObjectSound[0];
        [Tooltip("上のどれでもない物")]
        [SerializeField] SoundData otherObject;
        [SerializeField] SoundData water;

        /// <summary>foot（足元の位置）で、ground の上に立っているときの足音</summary>
        public SoundData Find(Vector3 foot, Collider ground)
        {
            if (WaterSurface.IsUnderWater(foot)) return water;
            if (ground == null) return otherTerrain;
            return ground.TryGetComponent(out Terrain terrain) ? OnTerrain(terrain, foot) : OnObject(ground);
        }

        SoundData OnTerrain(Terrain terrain, Vector3 foot)
        {
            TerrainLayer layer = StrongestLayer(terrain, foot);
            foreach (TerrainSound entry in terrainSounds) if (entry.layer == layer) return entry.sound;
            return otherTerrain;
        }

        /// <summary>その場所に、いちばん濃く塗ってあるもの</summary>
        static TerrainLayer StrongestLayer(Terrain terrain, Vector3 position)
        {
            TerrainData data = terrain.terrainData;
            Vector3 local = position - terrain.transform.position;
            int x = Mathf.Clamp((int)(local.x / data.size.x * data.alphamapWidth), 0, data.alphamapWidth - 1);
            int y = Mathf.Clamp((int)(local.z / data.size.z * data.alphamapHeight), 0, data.alphamapHeight - 1);
            float[,,] weights = data.GetAlphamaps(x, y, 1, 1);
            int best = 0;
            for (int i = 1; i < data.alphamapLayers; i++) if (weights[0, 0, i] > weights[0, 0, best]) best = i;
            return data.alphamapLayers > 0 ? data.terrainLayers[best] : null;
        }

        SoundData OnObject(Collider ground)
        {
            // 当たり判定だけが親にあって、見た目は子（LOD）にある物も多い
            Renderer body = ground.GetComponentInChildren<Renderer>();
            if (body == null) body = ground.GetComponentInParent<Renderer>();
            string material = body != null && body.sharedMaterial != null ? body.sharedMaterial.name : "";
            foreach (ObjectSound entry in objectSounds)
            {
                if (Contains(ground.name, entry.nameContains) || Contains(material, entry.nameContains)) return entry.sound;
            }
            return otherObject;
        }

        static bool Contains(string text, string part) => text.IndexOf(part, StringComparison.OrdinalIgnoreCase) >= 0;
    }
}
