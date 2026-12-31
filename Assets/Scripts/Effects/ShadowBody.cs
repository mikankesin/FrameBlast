using UnityEngine;

namespace FrameBlast.Effects
{
    /// <summary>影になった敵の見た目。体を黒っぽくして、まわりに黒いもやを出す</summary>
    public class ShadowBody : MonoBehaviour
    {
        static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        [Tooltip("体の色にかける色")]
        [SerializeField] Color tint = new Color(0.2f, 0.2f, 0.22f);
        [Tooltip("体のまわりに出すもや。空なら出さない")]
        [SerializeField] ParticleSystem mistPrefab;

        // 止める写真（EnemyPhotoStop）も体の色を変えるので、材質の方を変えておく
        void Start()
        {
            foreach (SkinnedMeshRenderer body in GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                foreach (Material material in body.materials)
                    if (material.HasProperty(BaseColorId)) material.SetColor(BaseColorId, material.GetColor(BaseColorId) * tint);
            }
            if (mistPrefab != null) Instantiate(mistPrefab, transform);
        }
    }
}
