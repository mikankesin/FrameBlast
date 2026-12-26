using FrameBlast.Combat;
using FrameBlast.Effects;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Enemies
{
    /// <summary>
    /// 自分のまわりに、しばらく残る雲（胞子など）を出す攻撃。
    /// 雲のプレハブに PhotoSubject を付けておくと、残っている間に写真に撮れる。
    /// </summary>
    public class EnemyCloudAttack : EnemyAttack
    {
        [Header("雲")]
        [SerializeField] LingeringCloud cloud;
        [Tooltip("雲が出る位置（敵から見た位置、m）")]
        [SerializeField] Vector3 offset = new Vector3(0f, 0.7f, 0f);
        [Tooltip("雲を出す時間（始まってからの秒）")]
        [SerializeField, Min(0f)] float releaseTime = 0.5f;
        [Tooltip("雲の属性")]
        [SerializeField] Element element = Element.None;

        [Header("見た目")]
        [Tooltip("雲を出す前の溜め（頭などの子に、消した状態で置いたもの）。空なら出さない")]
        [SerializeField] ChargeEffect chargeEffect;

        bool released;

        protected override void OnBegin()
        {
            released = false;
            if (chargeEffect != null) chargeEffect.Play(releaseTime);
        }

        protected override void OnCancel()
        {
            if (chargeEffect != null) chargeEffect.Stop();
        }

        protected override void OnTick(PlayerHitReceiver target)
        {
            if (released || Elapsed < releaseTime) return;
            released = true;
            if (chargeEffect != null) chargeEffect.Stop();
            LingeringCloud spawned = Instantiate(cloud, transform.TransformPoint(offset), Quaternion.identity);
            spawned.Release(new Hit(damage, element, 1f, Vector3.zero, gameObject), true);
        }
    }
}
