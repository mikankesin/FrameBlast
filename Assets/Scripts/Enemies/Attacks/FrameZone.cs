using System;
using FrameBlast.Audio;
using FrameBlast.Combat;
using FrameBlast.Effects;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Enemies
{
    /// <summary>
    /// 地面に出る写真の枠。時間がたつと弾けて、中にいる相手に当たる。
    /// 危ない広さ（dangerRadius）を渡すと逆になり、枠の外にいる相手に当たる。
    /// </summary>
    public class FrameZone : MonoBehaviour
    {
        static readonly int ColorId = Shader.PropertyToID("_Color");
        static readonly Color safeColor = new Color(0.55f, 1.3f, 1.15f);

        [Tooltip("写真の枠の形の目印")]
        [SerializeField] GroundMarker frameMarker;
        [Tooltip("逆の枠のときに、まわりの危ない所に出す目印")]
        [SerializeField] GroundMarker dangerMarker;
        [Tooltip("弾けるときに浮き上がる、写真の枠。1 m 四方で、上を向けて作っておく")]
        [SerializeField] Renderer rising;
        [SerializeField, Min(0f)] float riseHeight = 1.8f;
        [SerializeField, Min(0.05f)] float riseTime = 0.45f;
        [SerializeField, Min(0f)] float brightness = 3f;
        [SerializeField] SoundData showSound;
        [SerializeField] SoundData burstSound;

        GroundMarker frame;
        GroundMarker danger;
        MaterialPropertyBlock block;
        Hit hit;
        Vector2 size;
        Color color;
        float burstTime;
        float dangerRadius;
        Vector3 dangerCenter;
        Action<Vector3, float> burst;
        float age;
        bool hasBurst;

        bool IsSafeInside => dangerRadius > 0f;

        public void Show(Vector3 center, Quaternion rotation, Vector2 zoneSize, float time, Hit payload, Color warning, float outside, Vector3 outsideCenter, Action<Vector3, float> onBurst)
        {
            transform.SetPositionAndRotation(center, rotation);
            size = zoneSize;
            burstTime = time;
            hit = payload;
            color = warning;
            dangerRadius = outside;
            dangerCenter = outsideCenter;
            burst = onBurst;
            block = new MaterialPropertyBlock();
            rising.enabled = false;

            frame = Instantiate(frameMarker);
            frame.ShowRect(center - transform.forward * size.y * 0.5f, rotation, size.x, size.y, IsSafeInside ? safeColor : warning, IsSafeInside ? 0f : time, IsSafeInside ? time : 0.05f);
            if (IsSafeInside)
            {
                danger = Instantiate(dangerMarker);
                danger.ShowSector(dangerCenter, Quaternion.identity, 0f, dangerRadius, 360f, warning, time, 0.05f);
            }
            SoundPlayer.PlayAt(showSound, center);
        }

        /// <summary>弾ける前に消す</summary>
        public void Cancel()
        {
            if (hasBurst) return;
            if (frame != null) frame.Stop();
            if (danger != null) danger.Stop();
            Destroy(gameObject);
        }

        void Update()
        {
            age += Time.deltaTime;
            if (!hasBurst && age >= burstTime) Explode();
            if (!hasBurst) return;

            float share = (age - burstTime) / riseTime;
            if (share >= 1f)
            {
                Destroy(gameObject);
                return;
            }
            rising.transform.position = transform.position + Vector3.up * (0.15f + riseHeight * (1f - (1f - share) * (1f - share)));
            block.SetColor(ColorId, (IsSafeInside ? safeColor : color) * brightness * (1f - share));
            rising.SetPropertyBlock(block);
        }

        void Explode()
        {
            hasBurst = true;
            rising.enabled = true;
            rising.transform.localScale = new Vector3(size.x, 1f, size.y);
            SoundPlayer.PlayAt(burstSound, transform.position);
            ShowBursts();

            PlayerHitReceiver player = PlayerHitReceiver.Current;
            if (player == null) return;
            bool isInside = Contains(player.transform.position);
            bool isStruck = IsSafeInside ? !isInside && EnemyGroundAttack.IsStandingIn(player, new Vector3(dangerCenter.x, player.transform.position.y, dangerCenter.z), dangerRadius) : isInside;
            if (isStruck) player.ReceiveHit(hit);
        }

        void ShowBursts()
        {
            if (!IsSafeInside)
            {
                burst?.Invoke(transform.position + Vector3.up * 0.6f, size.y * 0.35f);
                return;
            }
            for (int i = 0; i < 6; i++)
            {
                Vector3 direction = Quaternion.Euler(0f, i * 60f, 0f) * Vector3.forward;
                Vector3 point = dangerCenter + direction * dangerRadius * 0.55f;
                if (!Contains(point)) burst?.Invoke(point + Vector3.up * 0.6f, 1.6f);
            }
        }

        bool Contains(Vector3 point)
        {
            Vector3 local = transform.InverseTransformPoint(point);
            return Mathf.Abs(local.x) <= size.x * 0.5f && Mathf.Abs(local.z) <= size.y * 0.5f && Mathf.Abs(local.y) < 2.5f;
        }
    }
}
