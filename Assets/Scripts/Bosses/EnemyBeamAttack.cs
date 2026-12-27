using FrameBlast.Combat;
using FrameBlast.Effects;
using FrameBlast.Enemies;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Bosses
{
    /// <summary>
    /// 光の線で、床をなぞる攻撃。狙いを付ける細い線が出たあと、太い光になって、ゆっくり相手を追う。
    /// 柱のかげに入れば当たらない。
    /// </summary>
    public class EnemyBeamAttack : EnemyAttack
    {
        static readonly int ColorId = Shader.PropertyToID("_Color");

        [Header("光の線")]
        [Tooltip("光が出る位置")]
        [SerializeField] Transform muzzle;
        [Tooltip("光の見た目。長さ 1m・太さ 1m で、前（Z）に向けて作っておく")]
        [SerializeField] Transform beam;
        [SerializeField] Renderer beamRenderer;
        [Tooltip("光が当たっている場所に出しておくもの")]
        [SerializeField] GameObject endGlow;
        [Tooltip("撃つ時間の範囲（始まってからの秒）。それまでは細い線で狙う")]
        [SerializeField] Vector2 fireWindow = new Vector2(1.4f, 3.4f);
        [Tooltip("狙っている間に、向きを追う速さ（度/秒）")]
        [SerializeField, Min(0f)] float aimTurnSpeed = 90f;
        [Tooltip("撃っている間に、向きを追う速さ（度/秒）。走れば逃げられるくらいにする")]
        [SerializeField, Min(0f)] float fireTurnSpeed = 18f;
        [SerializeField, Min(1f)] float maxLength = 40f;
        [Tooltip("狙っているときと、撃っているときの太さ（m）")]
        [SerializeField] Vector2 widths = new Vector2(0.05f, 0.55f);
        [SerializeField] Element element = Element.None;
        [Tooltip("さえぎるもの")]
        [SerializeField] LayerMask blockMask = ~0;
        [SerializeField, ColorUsage(true, true)] Color color = new Color(1f, 0.85f, 0.5f, 1f);
        [SerializeField] ChargeEffect chargeEffect;

        static readonly RaycastHit[] hits = new RaycastHit[16];

        MaterialPropertyBlock block;
        Vector3 direction;

        void Awake()
        {
            block = new MaterialPropertyBlock();
            Hide();
        }

        protected override void OnBegin()
        {
            direction = muzzle.forward;
            PlayerHitReceiver player = PlayerHitReceiver.Current;
            if (player != null) direction = (player.AimPoint - muzzle.position).normalized;
            if (chargeEffect != null) chargeEffect.Play(fireWindow.x);
        }

        protected override void OnCancel()
        {
            Hide();
            if (chargeEffect != null) chargeEffect.Stop();
        }

        protected override void OnTick(PlayerHitReceiver target)
        {
            bool firing = Elapsed >= fireWindow.x && Elapsed <= fireWindow.y;
            if (Elapsed > fireWindow.y)
            {
                Hide();
                return;
            }
            if (firing && chargeEffect != null) chargeEffect.Stop();

            if (target != null)
            {
                Vector3 wanted = target.AimPoint - muzzle.position;
                // 撃つ直前は狙いを止めて、よけるきっかけを作る
                float speed = firing ? fireTurnSpeed : Elapsed < fireWindow.x - 0.35f ? aimTurnSpeed : 0f;
                direction = Vector3.RotateTowards(direction, wanted.normalized, speed * Mathf.Deg2Rad * Time.deltaTime, 0f);
            }

            float length = Trace(firing ? widths.y * 0.4f : 0.02f, out PlayerHitReceiver struck);
            Draw(length, firing);
            if (firing && struck != null) struck.ReceiveHit(new Hit(damage, element, 1f, direction, gameObject));
        }

        /// <summary>光がどこまで届くか調べる。相手に当たれば struck に入る（相手は突き抜ける）</summary>
        float Trace(float radius, out PlayerHitReceiver struck)
        {
            struck = null;
            float length = maxLength;
            float playerDistance = float.MaxValue;
            int count = Physics.SphereCastNonAlloc(muzzle.position, radius, direction, hits, maxLength, blockMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                if (hits[i].transform.IsChildOf(transform)) continue;
                PlayerHitReceiver player = hits[i].collider.GetComponentInParent<PlayerHitReceiver>();
                if (player != null)
                {
                    playerDistance = hits[i].distance;
                    struck = player;
                }
                else length = Mathf.Min(length, hits[i].distance);
            }
            if (playerDistance > length) struck = null;
            return length;
        }

        void Draw(float length, bool firing)
        {
            float width = firing ? widths.y * (0.9f + 0.1f * Mathf.Sin(Time.time * 40f)) : widths.x;
            beam.gameObject.SetActive(true);
            beam.SetPositionAndRotation(muzzle.position, Quaternion.LookRotation(direction));
            Vector3 parent = beam.parent != null ? beam.parent.lossyScale : Vector3.one;
            beam.localScale = new Vector3(width / parent.x, width / parent.y, length / parent.z);
            beamRenderer.GetPropertyBlock(block);
            block.SetColor(ColorId, color * (firing ? 1f : 0.35f));
            beamRenderer.SetPropertyBlock(block);
            if (endGlow == null) return;
            endGlow.SetActive(firing);
            endGlow.transform.position = muzzle.position + direction * (length - 0.1f);
        }

        void Hide()
        {
            beam.gameObject.SetActive(false);
            if (endGlow != null) endGlow.SetActive(false);
        }

        void OnDisable() => Hide();
    }
}
