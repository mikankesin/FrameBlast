using System.Collections.Generic;
using FrameBlast.Audio;
using FrameBlast.Combat;
using FrameBlast.Effects;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.CameraSkills
{
    /// <summary>
    /// ドローンカメラ。そばに浮いていて、敵を撮ると、その写真の写しを撃つ。強さは、写しの威力の割合。
    /// 構えている間は、カメラの後ろにいるので、写真には写らない。
    /// </summary>
    public class DroneSkill : CameraSkill
    {
        [Tooltip("ドローンの見た目")]
        [SerializeField] Transform body;
        [Tooltip("プレイヤーから見た位置（m）")]
        [SerializeField] Vector3 offset = new Vector3(0.75f, 1.75f, -0.35f);
        [Tooltip("追いかける速さ")]
        [SerializeField, Min(0.1f)] float followSpeed = 6f;
        [Tooltip("上下に揺れる幅（m）と速さ")]
        [SerializeField] Vector2 bob = new Vector2(0.06f, 2.2f);
        [Tooltip("回る羽根")]
        [SerializeField] Transform[] rotors = new Transform[0];
        [SerializeField] float rotorSpeed = 1400f;
        [SerializeField] OneShotEffect shotEffect;
        [SerializeField] SoundData shotSound;

        Vector3 Home => Owner.transform.TransformPoint(offset) + Vector3.up * (Mathf.Sin(Time.time * bob.y) * bob.x);

        protected override void OnEquip() => body.SetPositionAndRotation(Home, Owner.transform.rotation);

        void LateUpdate()
        {
            Vector3 home = Home;
            // 旗で移動したときなど、遠く離れたら、すぐそばに出す
            bool isFar = (body.position - home).sqrMagnitude > 100f;
            float share = isFar ? 1f : 1f - Mathf.Exp(-followSpeed * Time.deltaTime);
            Vector3 position = Vector3.Lerp(body.position, home, share);
            body.SetPositionAndRotation(position, Quaternion.Slerp(body.rotation, Owner.transform.rotation, share));
            foreach (Transform rotor in rotors) rotor.Rotate(0f, rotorSpeed * Time.deltaTime, 0f, Space.Self);
        }

        public override void OnTaken(Photo photo, PhotoSubject subject, IReadOnlyList<PhotoSubject> exposed)
        {
            CombatTarget enemy = EnemyOf(subject);
            if (enemy == null || photo.Mode != null) return;
            Vector3 muzzle = body.position;
            Vector3 direction = (enemy.AimPoint - muzzle).normalized;
            body.rotation = Quaternion.LookRotation(direction);
            EffectPlayer.PlayAt(shotEffect, muzzle, body.rotation);
            SoundPlayer.PlayAt(shotSound, muzzle);
            Owner.Launcher.LaunchCopy(photo, muzzle, enemy, Owner.Launcher.HitOf(photo, Strength), 0);
        }
    }
}
