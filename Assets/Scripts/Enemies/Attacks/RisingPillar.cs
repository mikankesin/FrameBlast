using FrameBlast.Audio;
using FrameBlast.Combat;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Enemies
{
    /// <summary>
    /// 地面から突き上がる柱（岩・氷・炎など）。出た瞬間に、近くにいる相手に当たる。しばらく残って、引っ込む。
    /// PhotoSubject を付けておくと、残っている間に、その属性の写真に撮れる。
    /// </summary>
    public class RisingPillar : MonoBehaviour
    {
        [Tooltip("柱の属性")]
        [SerializeField] Element element = Element.None;
        [Tooltip("伸び縮みさせる見た目")]
        [SerializeField] Transform body;
        [Tooltip("当たる広さ（半径、m）")]
        [SerializeField, Min(0.1f)] float radius = 0.8f;
        [Tooltip("伸びる時間・残っている時間・引っ込む時間（秒）")]
        [SerializeField] Vector3 times = new Vector3(0.12f, 1.3f, 0.35f);
        [Tooltip("残っている間、ゆっくり回る速さ（度/秒）。水や炎の柱に使う")]
        [SerializeField] float turnSpeed;
        [SerializeField] SoundData riseSound;

        Hit hit;
        Vector3 fullScale;
        float age;
        bool hasHit;

        public Element Element => element;
        public float Radius => radius;

        public void Rise(Hit payload, float scale)
        {
            hit = payload;
            fullScale = body.localScale * scale;
            Stretch(0f);
            SoundPlayer.PlayAt(riseSound, transform.position);
        }

        void Update()
        {
            age += Time.deltaTime;
            float leaving = age - times.x - times.y;
            Stretch(leaving > 0f ? 1f - leaving / times.z : age / times.x);
            if (turnSpeed != 0f) body.Rotate(0f, turnSpeed * Time.deltaTime, 0f, Space.Self);
            if (leaving >= times.z)
            {
                Destroy(gameObject);
                return;
            }
            // 突き上がるときだけ当たる
            if (hasHit || age > times.x + 0.1f || !EnemyGroundAttack.IsStandingIn(PlayerHitReceiver.Current, transform.position, radius)) return;
            hasHit = true;
            PlayerHitReceiver.Current.ReceiveHit(hit);
        }

        void Stretch(float share)
        {
            share = Mathf.Clamp01(share);
            body.localScale = new Vector3(fullScale.x * Mathf.Lerp(0.6f, 1f, share), fullScale.y * Mathf.Max(0.02f, share), fullScale.z * Mathf.Lerp(0.6f, 1f, share));
        }
    }
}
