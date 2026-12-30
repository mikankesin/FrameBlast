using FrameBlast.Combat;
using FrameBlast.Effects;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.CameraSkills
{
    /// <summary>
    /// 現像トラップ。1 枚で撃った写真が落ちたところに、写真の枠がしばらく残り、中の敵に当たり続ける。
    /// 強さは、1 回に当たる威力の割合。
    /// </summary>
    public class DevelopTrapSkill : CameraSkill
    {
        [Tooltip("地面に残る枠。当たる広さと時間は、これで決める")]
        [SerializeField] LingeringCloud trap;
        [Tooltip("地面に出す、写真の枠の光")]
        [SerializeField] GroundMarker frameMarker;
        [Tooltip("枠の縦と横の比（横 ÷ 縦）")]
        [SerializeField, Min(0.1f)] float aspect = 1.4f;
        [SerializeField, Min(0f)] float brightness = 1.4f;
        [Tooltip("空中で当たったとき、これより下に地面がなければ残さない（m）")]
        [SerializeField, Min(0.5f)] float dropHeight = 6f;

        LingeringCloud current;
        GroundMarker currentFrame;

        public override void OnLaunched(PhotoShot shot)
        {
            if (!shot.IsSolo) return;
            Hit hit = shot.Hit.WithDamage(shot.Hit.Damage * Strength);
            shot.Projectile.Finished += point => Place(point, hit);
        }

        void Place(Vector3 point, Hit hit)
        {
            if (this == null || !GroundProbe.TryFind(point + Vector3.up, dropHeight + 1f, out RaycastHit ground)) return;

            // 前の枠は、新しいものと入れ替える
            if (current != null) Destroy(current.gameObject);
            if (currentFrame != null) currentFrame.Stop();

            current = Instantiate(trap, ground.point, Quaternion.identity);
            current.Release(hit, false);
            if (frameMarker == null) return;
            float height = current.Radius * 1.6f;
            Quaternion facing = Quaternion.Euler(0f, Owner.transform.eulerAngles.y, 0f);
            currentFrame = Instantiate(frameMarker);
            currentFrame.ShowRect(ground.point - facing * Vector3.forward * height * 0.5f, facing, height * aspect, height, ElementColors.For(hit.Element) * brightness, 0.4f, current.Duration - 0.4f);
        }
    }
}
