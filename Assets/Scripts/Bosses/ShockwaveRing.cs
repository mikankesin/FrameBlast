using FrameBlast.Audio;
using FrameBlast.Combat;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Bosses
{
    /// <summary>
    /// 地面を広がっていく衝撃波。輪に触れるとダメージを受ける。跳べば、下をくぐらせてよけられる。
    /// 見た目（ring）は、半径 1m の大きさで作っておく。
    /// </summary>
    public class ShockwaveRing : MonoBehaviour
    {
        static readonly int ColorId = Shader.PropertyToID("_Color");

        [SerializeField] Transform ring;
        [SerializeField] Renderer[] renderers = new Renderer[0];
        [Tooltip("広がる速さ（m/秒）")]
        [SerializeField, Min(0.1f)] float speed = 9f;
        [Tooltip("広がり始めるときの半径（m）")]
        [SerializeField, Min(0f)] float startRadius = 1.5f;
        [Tooltip("ここまで広がったら消える（m）")]
        [SerializeField, Min(1f)] float maxRadius = 18f;
        [Tooltip("当たる幅（m）")]
        [SerializeField, Min(0.05f)] float width = 0.7f;
        [Tooltip("当たる高さ（m）。足がこれより上にあれば当たらない")]
        [SerializeField, Min(0.05f)] float height = 0.55f;
        [SerializeField, ColorUsage(true, true)] Color color = new Color(1f, 0.7f, 0.35f, 1f);
        [SerializeField] SoundData sound;

        MaterialPropertyBlock block;
        Hit hit;
        float radius;
        bool hasHit;

        /// <summary>広げ始める</summary>
        public void Release(Hit payload)
        {
            hit = payload;
            radius = startRadius;
            block = new MaterialPropertyBlock();
            SoundPlayer.PlayAt(sound, transform.position);
            Draw();
        }

        void Update()
        {
            radius += speed * Time.deltaTime;
            if (radius >= maxRadius)
            {
                Destroy(gameObject);
                return;
            }
            Draw();
            TryHit(PlayerHitReceiver.Current);
        }

        void TryHit(PlayerHitReceiver player)
        {
            if (hasHit || player == null) return;
            Vector3 to = player.transform.position - transform.position;
            if (to.y > height || to.y < -1f) return;
            to.y = 0f;
            if (Mathf.Abs(to.magnitude - radius) > width * 0.5f) return;
            hasHit = true;
            player.ReceiveHit(hit.At(player.AimPoint, to.normalized));
        }

        void Draw()
        {
            ring.localScale = new Vector3(radius, 1f, radius);
            // 広がるほど薄くなる
            float level = 1f - Mathf.InverseLerp(maxRadius * 0.6f, maxRadius, radius);
            foreach (Renderer r in renderers)
            {
                r.GetPropertyBlock(block);
                block.SetColor(ColorId, color * level);
                r.SetPropertyBlock(block);
            }
        }
    }
}
